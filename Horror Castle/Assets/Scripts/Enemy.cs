using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float speed = 3f;

    [SerializeField]
    private float changePeriod = 2f;

    static readonly Vector2[] Directions =
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right,
    };

    static readonly int FacingXParam = Animator.StringToHash("FacingX");
    static readonly int FacingYParam = Animator.StringToHash("FacingY");

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        InvokeRepeating(nameof(ChangeDirection), 0f, changePeriod);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void ChangeDirection()
    {
        direction = Directions[Random.Range(0, Directions.Length)];
        animator.SetFloat(FacingXParam, direction.x);
        animator.SetFloat(FacingYParam, direction.y);
    }
}
