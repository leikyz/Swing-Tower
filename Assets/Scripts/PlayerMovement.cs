using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dragThreshold = 20f;

    private CharacterController controller;
    private Vector2 dragStart;
    private bool isDragging;
    private bool isMoving;

    private Vector3 startPosition;

    void Start()
    {
        // Cache the CharacterController reference
        controller = GetComponent<CharacterController>();
        startPosition = transform.position;
    }

    void Update()
    {
        // Stop movement if the game is finished
        if (GameManager.Instance.IsFinished)
            return;

        animator.SetBool("IsMoving", isMoving);

        if (Input.GetMouseButtonDown(0))
        {
            dragStart = Input.mousePosition;
            isDragging = true;
        }

        // Touch / mouse is held
        if (Input.GetMouseButton(0) && isDragging)
        {
            Vector2 currentPos = Input.mousePosition;
            Vector2 dragDelta = currentPos - dragStart;

            // Ignore small drags to prevent accidental movement
            if (dragDelta.magnitude > dragThreshold)
            {
                // Convert screen drag direction to world direction
                Vector3 dir = new Vector3(dragDelta.x, 0f, dragDelta.y).normalized;

                transform.forward = dir;

                Vector3 moveVelocity = dir * speed;

                controller.Move(moveVelocity * Time.deltaTime);
                isMoving = true;
            }
            else
            {
                isMoving = false;
            }
        }

        // Touch / mouse released
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            isMoving = false;
        }
    }
    public void Teleport()
    {
        controller.enabled = false;
        transform.position = startPosition;
        controller.enabled = true;
    }
}
