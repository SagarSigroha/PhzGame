using UnityEngine;

public class BallBehavior : MonoBehaviour
{
    DistanceJoint2D joint;
    bool hasFallen = false;

    void Start()
    {
        joint = GetComponent<DistanceJoint2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasFallen && (collision.collider.CompareTag("Player1") || collision.collider.CompareTag("Player2")))
        {
            hasFallen = true;
            Destroy(joint); // break the rope
            GetComponent<Rigidbody2D>().gravityScale = 3; // fall faster
            FindObjectOfType<GameManager>().BallCollected(collision.collider.tag);
        }
    }
}
