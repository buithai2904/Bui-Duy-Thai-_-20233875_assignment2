using UnityEngine;

public class PlayerLocomotionManager : MonoBehaviour
{
    [Header("Moving Properties")]
    public float moveSpeed = 5f;
    public bool allowToMove = true;

    private Rigidbody2D rb;
    private Vector2 moveDirection;

    public void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetMoveInput(float x, float y)
    {
        moveDirection = new Vector2(x, y);
    }

    public void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (!allowToMove)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = moveDirection * moveSpeed;
    }
}