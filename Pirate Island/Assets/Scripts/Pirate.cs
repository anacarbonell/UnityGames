using UnityEngine;

public class Pirate : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private Transform endPoint;

    static readonly int WaveParam = Animator.StringToHash("Wave");

    public void Celebrate()
    {
        animator.SetTrigger(WaveParam);
        transform.position = endPoint.position;
        transform.rotation = endPoint.rotation;
    }
}
