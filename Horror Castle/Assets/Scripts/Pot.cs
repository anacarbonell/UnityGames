using UnityEngine;

public class Pot : MonoBehaviour
{
    [SerializeField]
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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
}
