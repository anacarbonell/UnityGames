using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerState
{
    Moving,
    Attacking,
}

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed = 3f;

    [SerializeField]
    private float pickRadius = 1f;

    [SerializeField]
    private LayerMask pickableLayer;

    [SerializeField]
    private LayerMask obstaclesLayer;

    [SerializeField]
    private LayerMask enemiesLayer;

    [SerializeField]
    private Transform itemHolder;

    static readonly int FacingXParam = Animator.StringToHash("FacingX");
    static readonly int FacingYParam = Animator.StringToHash("FacingY");
    static readonly int MovingParam = Animator.StringToHash("Moving");
    static readonly int AttackParam = Animator.StringToHash("Attack");
    static readonly int InteractParam = Animator.StringToHash("Interact");

    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;
    private InputAction moveAction;
    private InputAction attackAction;
    private InputAction interactAction;

    private PlayerState state = PlayerState.Moving;

    const int PotLayer = 1;

    private Vector2 direction;
    private Vector2 facing;
    private bool requestAttack;
    private bool requestInteraction;
    private Pot heldPot;
    private bool carrying = false;
    private Vector2 potOffset;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        attackAction = InputSystem.actions.FindAction("Attack");
        interactAction = InputSystem.actions.FindAction("Interact");
        ChangeState(state);
    }

    void Update()
    {
        direction = moveAction.ReadValue<Vector2>();

        if (attackAction.WasPressedThisFrame())
        {
            requestAttack = true;
        }

        if (interactAction.WasPerformedThisFrame())
        {
            requestInteraction = true;
        }
    }

    void FixedUpdate()
    {
        switch (state)
        {
            case PlayerState.Moving:
                UpdateMoving();
                break;
            case PlayerState.Attacking:
                UpdateAttacking();
                break;
        }
    }

    private void UpdateMoving()
    {
        if (requestInteraction)
        {
            requestInteraction = false;
            if (heldPot == null)
            {
                TryPickUp();
            }
            else
            {
                TryDropPot();
            }
            return;
        }

        if (requestAttack)
        {
            requestAttack = false;
            ChangeState(PlayerState.Attacking);
            return;
        }

        rb.linearVelocity = direction * speed;

        bool isMoving = !direction.Equals(Vector2.zero);
        if (isMoving)
        {
            facing = RoundToAxis(direction);
            animator.SetFloat(FacingXParam, facing.x);
            animator.SetFloat(FacingYParam, facing.y);
        }
        animator.SetBool(MovingParam, isMoving);
    }

    private void UpdateAttacking()
    {
        if (requestAttack)
        {
            requestAttack = false;
        }
    }

    private void ChangeState(PlayerState newState)
    {
        state = newState;
        if (state == PlayerState.Attacking)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger(AttackParam);
            if (heldPot == null)
                audioSource.Play();
        }
    }

    private Vector2 RoundToAxis(Vector2 value)
    {
        if (Mathf.Abs(value.x) > Mathf.Abs(value.y))
        {
            return new Vector2(value.x > 0 ? 1 : -1, 0);
        }
        return new Vector2(0, value.y > 0 ? 1 : -1);
    }

    public void EndAttack()
    {
        ChangeState(PlayerState.Moving);
        carrying = false;
    }

    private void TryPickUp()
    {
        Collider2D hit = Physics2D.OverlapCircle(rb.position, pickRadius, pickableLayer);
        if (hit != null)
        {
            heldPot = hit.GetComponent<Pot>();
            animator.SetTrigger(InteractParam);
            carrying = true;
        }
    }

    public void PickUp()
    {
        heldPot.PickUp(itemHolder);
    }

    private void TryDropPot()
    {
        Collider2D potCollider = heldPot.gameObject.GetComponent<Collider2D>();
        RaycastHit2D hit = Physics2D.BoxCast(
            rb.position + potCollider.offset,
            potCollider.bounds.size * 0.8f,
            0,
            facing,
            1f,
            pickableLayer | obstaclesLayer | enemiesLayer
        );
        if (hit.normal.Equals(Vector2.zero))
        {
            potOffset = potCollider.offset;
            animator.SetTrigger(InteractParam);
            carrying = false;
        }
    }

    public void DropPot()
    {
        heldPot.Drop(rb.position + facing + potOffset);
        heldPot = null;
    }

    public void SetCarrying()
    {
        animator.SetLayerWeight(PotLayer, carrying ? 1 : 0);
        foreach (Transform child in transform)
        {
            if (child.CompareTag("Weapon"))
            {
                child.gameObject.SetActive(!carrying);
            }
        }
    }

    public void ReleasePot()
    {
        if (state == PlayerState.Attacking)
        {
            heldPot.Throw(facing, rb.position);
            heldPot = null;
        }
        else
        {
            DropPot();
        }
    }
}
