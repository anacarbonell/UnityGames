using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed = 3f;

    static readonly int FacingXParam = Animator.StringToHash("FacingX");
    static readonly int FacingYParam = Animator.StringToHash("FacingY");
    static readonly int MovingParam = Animator.StringToHash("Moving");

    private Rigidbody2D rb;
    private Animator animator;
    private InputAction moveAction;

    private Vector2 direction;
    private Vector2 facing;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
    }

    void Update()
    {
        direction = moveAction.ReadValue<Vector2>();
        bool isMoving = !direction.Equals(Vector2.zero);

        if (isMoving)
        {
            facing = RoundToAxis(direction);
            animator.SetFloat(FacingXParam, facing.x);
            animator.SetFloat(FacingYParam, facing.y);
        }
        animator.SetBool(MovingParam, isMoving);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    Vector2 RoundToAxis(Vector2 value)
    {
        if (Mathf.Abs(value.x) > Mathf.Abs(value.y))
        {
            return new Vector2(value.x > 0 ? 1 : -1, 0);
        }
        return new Vector2(0, value.y > 0 ? 1 : -1);
    }
}
