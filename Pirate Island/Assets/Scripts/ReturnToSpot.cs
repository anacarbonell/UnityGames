using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ReturnToSpot : MonoBehaviour
{
    [SerializeField]
    private float maxDistance = 0.5f;

    [SerializeField]
    private float waitTime = 2f;

    private XRGrabInteractable grab;
    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool waiting = false;

    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        startPosition = rb.position;
        startRotation = rb.rotation;
    }

    void Update()
    {
        if (
            !waiting
            && !grab.isSelected
            && Vector3.Distance(rb.position, startPosition) > maxDistance
            && rb.linearVelocity.magnitude < 0.1f
        )
        {
            Invoke(nameof(GoBack), waitTime);
        }
    }

    private void GoBack()
    {
        if (!grab.isSelected)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPosition;
            rb.rotation = startRotation;
        }
        waiting = false;
    }
}
