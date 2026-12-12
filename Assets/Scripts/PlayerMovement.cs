
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;

    private Rigidbody2D rb;
    private float movement;
    private bool canMove = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement = canMove
            ? Input.GetAxisRaw("Horizontal")
            : 0f;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            movement * moveSpeed,
            rb.linearVelocity.y
        );
    }

    public void SetCanMove(bool value)
    {
        canMove = value;

        if (!value)
        {
            movement = 0f;
            rb.linearVelocity = new Vector2(
                0f, rb.linearVelocity.y
            );
        }
    }
}