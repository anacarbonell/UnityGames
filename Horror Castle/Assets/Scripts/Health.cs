using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    [SerializeField]
    private float startingHealth = 3f;

    [SerializeField]
    private AudioClip hurtClip;

    private AudioSource audioSource;

    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }

    void Awake()
    {
        MaxHealth = startingHealth;
        CurrentHealth = startingHealth;
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(float damage)
    {
        audioSource.PlayOneShot(hurtClip);
        CurrentHealth = Mathf.Clamp(CurrentHealth - damage, 0f, MaxHealth);
        if (CurrentHealth == 0)
        {
            SceneManager.LoadScene(0);
        }
    }
}
