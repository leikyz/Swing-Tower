using UnityEngine;

public class WreckingBall : MonoBehaviour
{
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private float maxAngle = 45.0f;
    [SerializeField] private float startDelay = 0f;

    [SerializeField] private Transform ball;
    [SerializeField] private LineRenderer ropeLine;

    private Quaternion startRotation;

    // Store initial rotation and setup rope line
    void Start()
    {
        startRotation = transform.rotation;

        if (ropeLine != null)
        {
            ropeLine.positionCount = 2;
            ropeLine.startWidth = 0.1f;
            ropeLine.endWidth = 0.1f;
        }
    }

    // Swing the wrecking ball and update rope line
    void Update()
    {
        float angle = maxAngle * Mathf.Sin((Time.time + startDelay) * speed);
        transform.rotation = startRotation * Quaternion.Euler(0, 0, angle);

        if (ropeLine != null && ball != null)
        {
            ropeLine.SetPosition(0, transform.position);
            ropeLine.SetPosition(1, ball.position);
        }
    }
}
