using UnityEngine;
using TMPro;

public class RingTrigger3D : MonoBehaviour
{
    public TextMeshProUGUI winText;
    bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (finished) return;

        if (other.CompareTag("Player1"))
        {
            winText.text = "RED WINS!";
            Time.timeScale = 0f; // Stop the game
            finished = true;
        }

        if (other.CompareTag("Player2"))
        {
            winText.text = "GREEN WINS!";
            Time.timeScale = 0f;
            finished = true;
        }
    }
}
