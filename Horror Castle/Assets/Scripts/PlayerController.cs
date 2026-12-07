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

    static readonly int FacingXParam = Animator.StringToHash("FacingX");
    static readonly int FacingYParam = Animator.StringToHash("FacingY");
    static readonly int MovingParam = Animator.StringToHash("Moving");
    static readonly int AttackParam = Animator.StringToHash("Attack");

    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;
    private InputAction moveAction;
    private InputAction attackAction;

    private PlayerState state = PlayerState.Moving;

    private Vector2 direction;
    private Vector2 facing;
    private bool requestAttack;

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
        ChangeState(state);
    }

    void Update()
    {
        direction = moveAction.ReadValue<Vector2>();

        if (attackAction.WasPressedThisFrame())
        {
            requestAttack = true;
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
    }
}
