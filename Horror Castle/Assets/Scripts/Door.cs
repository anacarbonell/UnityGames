using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField]
    private Sprite[] sprites = new Sprite[2];

    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    private bool isOpen = false;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    public void ToggleDoor(bool open)
    {
        isOpen = open;
        boxCollider.enabled = !isOpen;
        spriteRenderer.sortingOrder = isOpen ? 2 : -1;
        spriteRenderer.sprite = sprites[isOpen ? 1 : 0];
        audioSource.Play();
    }
}
