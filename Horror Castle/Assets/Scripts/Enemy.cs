using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField]
    private float speed = 1.5f;

    [SerializeField]
    private float changePeriod = 4f;

    [SerializeField]
    private float damage = 0.5f;

    [SerializeField]
    private AudioClip ghostClip;

    [SerializeField]
    private float soundMaxPeriod = 7f;

    [SerializeField]
    private float soundMinPeriod = 2f;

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

        float soundPeriod = Random.Range(soundMinPeriod, soundMaxPeriod);
        InvokeRepeating(nameof(MakeSound), soundPeriod, soundPeriod);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void ChangeDirection()
    {
        SetDirection(Directions[Random.Range(0, Directions.Length)]);
    }

    private void MakeSound()
    {
        audioSource.PlayOneShot(ghostClip);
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Health>().TakeDamage(damage);
        }
        SetDirection(-direction);
    }

    private void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
        animator.SetFloat(FacingXParam, direction.x);
        animator.SetFloat(FacingYParam, direction.y);
    }
}
