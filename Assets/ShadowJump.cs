using UnityEngine;

public class ShadowJump : MonoBehaviour
{
    public float jumpForce = 12f;
    public float gravityMultiplier = 2f;        // Applied when falling
    public float lowJumpMultiplier = 1.5f;      // Applied at apex (when rising slowly)

    public Transform groundCheck;
    public LayerMask groundLayer;
    public LayerMask lightLayer;

    private Rigidbody2D rb;

    bool isGrounded => Physics2D.OverlapCircle(groundCheck.position, 0.1f, groundLayer);
    bool isInLight => Physics2D.OverlapCircle(transform.position, 0.1f, lightLayer);

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Jump trigger
        if (Input.GetButtonDown("Jump") && isGrounded && !isInLight)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        ApplyCustomGravity();
    }

    void ApplyCustomGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            // Falling — apply stronger gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (gravityMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            // Rising but jump button released — apply light extra gravity
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }
}
