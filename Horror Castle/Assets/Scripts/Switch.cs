using UnityEngine;

public class Switch : MonoBehaviour
{
    [SerializeField]
    private Door[] doors = new Door[2];

    [SerializeField]
    private Sprite[] sprites = new Sprite[2];

    [SerializeField]
    private GameObject hall;

    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;

    private bool isOn = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Weapon"))
        {
            isOn = !isOn;
            spriteRenderer.sprite = sprites[isOn ? 1 : 0];
            audioSource.Play();
            foreach (Door door in doors)
            {
                door.ToggleDoor(isOn);
            }
            hall.SetActive(isOn);
        }
    }
}
