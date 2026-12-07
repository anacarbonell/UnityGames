using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float speed = 1.5f;

    [SerializeField]
    private float changePeriod = 4f;

    static readonly Vector2[] Directions =
    {
        Vector2.up,
        Vector2.down,
        Vector2.left,
        Vector2.right,
    };

    static readonly int FacingXParam = Animator.StringToHash("FacingX");
    static readonly int FacingYParam = Animator.StringToHash("FacingY");
    static readonly int DieParam = Animator.StringToHash("Die");

    private Rigidbody2D rb;
    private Animator animator;
    private AudioSource audioSource;
    private Collider2D collider2d;

    private Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        collider2d = GetComponent<Collider2D>();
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

    public void Die()
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Weapon"))
        {
            CancelInvoke();
            collider2d.enabled = false;
            direction = Vector2.zero;
            animator.SetTrigger(DieParam);
            audioSource.Play();
        }
    }
}
