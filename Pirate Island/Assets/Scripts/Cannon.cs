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

    public void Fire()
    {
        StartCoroutine(FireAfterDelay());
    }

    private IEnumerator FireAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        cannonBall.SetActive(false);
        barricade.SetActive(false);
        nextZone.SetActive(true);
    }
}
