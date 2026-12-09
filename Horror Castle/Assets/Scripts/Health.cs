using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField]
    private float startingHealth = 3f;

    [SerializeField]
    private AudioClip hurtClip;

    [SerializeField]
    private float invulnerabilityTime = 1.5f;

    [SerializeField]
    private int flashes = 5;

    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    private bool invulnerable = false;

    void Awake()
    {
        MaxHealth = startingHealth;
        CurrentHealth = startingHealth;
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void TakeDamage(float damage)
    {
        if (invulnerable)
            return;

        audioSource.PlayOneShot(hurtClip);
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
        StartCoroutine(Invulnerability());
        if (CurrentHealth == 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    private IEnumerator Invulnerability()
    {
        invulnerable = true;
        float delay = invulnerabilityTime / (flashes * 2);
        for (int i = 0; i < flashes; i++)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(delay);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(delay);
        }
        invulnerable = false;
    }
}
