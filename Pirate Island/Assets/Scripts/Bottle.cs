using UnityEngine;

public class Bottle : MonoBehaviour
{
    [SerializeField]
    private CodeScroll scroll;

    [SerializeField]
    private int digitIndex;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Dagger"))
        {
            audioSource.Play();
            scroll.Reveal(digitIndex);
            gameObject.SetActive(false);
        }
    }
}
