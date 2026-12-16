using UnityEngine;

public class Bottle : MonoBehaviour
{
    [SerializeField]
    private CodeScroll scroll;

    [SerializeField]
    private int digitIndex;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Dagger"))
        {
            scroll.Reveal(digitIndex);
            gameObject.SetActive(false);
        }
    }
}
