using UnityEngine;

public class Player2Control : MonoBehaviour
{
    Rigidbody2D rb;
    public float jumpForce = 7f;
    public float sideForce = 3f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Jump L
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(-sideForce, jumpForce), ForceMode2D.Impulse);
        }

        // Jump R
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(sideForce, jumpForce), ForceMode2D.Impulse);
        }
    }
}
