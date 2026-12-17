using System.Collections;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    [SerializeField]
    private GameObject cannonBall;

    [SerializeField]
    private GameObject barricade;

    [SerializeField]
    private GameObject nextZone;

    [SerializeField]
    private float delay = 1f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Fire()
    {
        StartCoroutine(FireAfterDelay());
    }

    private IEnumerator FireAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        audioSource.Play();
        cannonBall.SetActive(false);
        barricade.SetActive(false);
        nextZone.SetActive(true);
    }
}
