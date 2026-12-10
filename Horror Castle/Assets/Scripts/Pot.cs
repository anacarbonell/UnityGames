using System.Collections;
using UnityEngine;

public class Pot : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private GameObject shadow;

    [SerializeField]
    private Sprite crashedPot;

    [SerializeField]
    private float distance = 5;

    [SerializeField]
    private float duration = 1;

    [SerializeField]
    private GameObject heartPrefab;

    private Rigidbody2D rb;
    private Collider2D collider2d;
    private AudioSource audioSource;

    private bool crashed = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        collider2d = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    public void PickUp(Transform holder)
    {
        rb.simulated = false;
        transform.SetParent(holder);
        transform.localPosition = Vector3.zero;
        spriteRenderer.sortingOrder = 1;
    }

    public void Drop(Vector2 position)
    {
        rb.simulated = true;
        transform.SetParent(null);
        transform.localPosition = position;
        spriteRenderer.sortingOrder = -1;
    }

    public void Throw(Vector2 direction, Vector2 ground)
    {
        float startHeight = transform.position.y - ground.y;
        transform.SetParent(null);
        transform.localPosition = ground;
        spriteRenderer.transform.localPosition = new Vector2(0, startHeight);
        collider2d.isTrigger = true;
        gameObject.tag = "Weapon";
        rb.simulated = true;
        StartCoroutine(Fly(direction, startHeight));
    }

    private IEnumerator Fly(Vector2 direction, float startHeight)
    {
        Vector2 start = rb.position;
        Vector2 end = start + direction * distance;
        shadow.SetActive(true);
        float elapsed = 0;

        while (elapsed < duration && !crashed)
        {
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp(elapsed / duration, 0, 1);
            rb.MovePosition(Vector2.Lerp(start, end, t));
            float arc = 4 * t * (1 - t);
            float height = Mathf.Lerp(startHeight, 0, t) + arc;
            spriteRenderer.transform.localPosition = new Vector2(0, height);
            yield return new WaitForFixedUpdate();
        }

        Break();
    }

    private void Break()
    {
        spriteRenderer.sprite = crashedPot;
        shadow.SetActive(false);
        gameObject.tag = "Untagged";
        collider2d.enabled = false;
        rb.simulated = false;
        spriteRenderer.transform.localPosition = Vector2.zero;
        spriteRenderer.sortingOrder = -1;
        audioSource.Play();
        Invoke(nameof(DropHeart), audioSource.clip.length);
        Destroy(gameObject, audioSource.clip.length);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.isTrigger && !collision.CompareTag("Player"))
        {
            crashed = true;
        }
    }

    private void DropHeart()
    {
        float random = Random.Range(0f, 1f);
        if (random > 0.4)
            Instantiate(heartPrefab, transform.position, Quaternion.identity);
    }
}
