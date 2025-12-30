using UnityEngine;

public class PlayerMovement3D : MonoBehaviour
{
    public float sideForce = 5f;
    public float jumpForce = 6f;
    public bool isPlayerOne;

    Rigidbody rb;

    void Start() {
        rb = GetComponent<Rigidbody>();
    }

    void Update() {

        if (isPlayerOne) {
            if (Input.GetKeyDown(KeyCode.D))
                rb.AddForce(Vector3.right * sideForce + Vector3.up * jumpForce, ForceMode.Impulse);

            if (Input.GetKeyDown(KeyCode.A))
                rb.AddForce(Vector3.left * sideForce + Vector3.up * jumpForce, ForceMode.Impulse);
        }
        else {
            if (Input.GetKeyDown(KeyCode.RightArrow))
                rb.AddForce(Vector3.right * sideForce + Vector3.up * jumpForce, ForceMode.Impulse);

            if (Input.GetKeyDown(KeyCode.LeftArrow))
                rb.AddForce(Vector3.left * sideForce + Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }
}
