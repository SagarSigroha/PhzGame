using UnityEngine;

public class Player1Control : MonoBehaviour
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
        // Jump Left
        if (Input.GetKeyDown(KeyCode.A))
        {
            rb.linearVelocity = Vector2.zero; // reset cntrl
            rb.AddForce(new Vector2(-sideForce, jumpForce), ForceMode2D.Impulse);
        }

        // Jump Rt
        if (Input.GetKeyDown(KeyCode.D))
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(sideForce, jumpForce), ForceMode2D.Impulse);
        }
    }
}
