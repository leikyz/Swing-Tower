using UnityEngine;

public class SmoothCamera : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Range(0.01f, 1f)]
    private float smoothTime = 0.25f;

    private Vector3 offset;
    private Vector3 currentVelocity = Vector3.zero;

    // Compute initial offset from the target
    void Start()
    {
        if (target == null) return;
        offset = transform.position - target.position;
    }

    // Smoothly follow the target after movement
    void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);
    }
}
