using UnityEngine;

public class RoomCamera : MonoBehaviour
{
    [SerializeField]
    private GameObject roomCamera;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            roomCamera.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            roomCamera.SetActive(false);
        }
    }
}
