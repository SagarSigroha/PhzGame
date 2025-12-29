using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject ballPrefab;
    public GameObject anchorPrefab;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI instructionText;

    public Transform player1;
    public Transform player2;
    public float safeDistance = 2.5f;

    int p1Score = 0;
    int p2Score = 0;
    public int winningScore = 7;

    bool gameStarted = false;

    void Start()
    {
        gameStarted = false;
        instructionText.gameObject.SetActive(true);
        scoreText.text = "P1: 0  |  P2: 0";
    }

    void Update()
    {
        // Start game
        if (!gameStarted && Input.GetKeyDown(KeyCode.Return) && p1Score < winningScore && p2Score < winningScore)
        {
            StartGame();
        }

        // Restart game AFTER winning
        if (!gameStarted && (p1Score >= winningScore || p2Score >= winningScore) 
            && Input.GetKeyDown(KeyCode.Return))
        {
            RestartGame();
        }
    }

    void StartGame()
    {
        gameStarted = true;
        instructionText.gameObject.SetActive(false);
        SpawnNewBall();
    }

    public void BallCollected(string playerTag)
    {
        if (!gameStarted) return;

        if (playerTag == "Player1") p1Score++;
        if (playerTag == "Player2") p2Score++;

        UpdateScoreUI();

        // Win cases
        if (p1Score >= winningScore)
        {
            GameOver("PLAYER 1 WINS");
            return;
        }

        if (p2Score >= winningScore)
        {
            GameOver("PLAYER 2 WINS");
            return;
        }

        SpawnNewBall();
    }

    void GameOver(string message)
    {
        gameStarted = false;
        instructionText.gameObject.SetActive(true);
        instructionText.text = message + "\n\nPress ENTER to Restart";

        // Remove leftover objectss
        foreach (var b in GameObject.FindGameObjectsWithTag("Ball")) Destroy(b);
        foreach (var a in GameObject.FindGameObjectsWithTag("Anchor")) Destroy(a);
    }

    public void RestartGame()
    {
        p1Score = 0;
        p2Score = 0;
        scoreText.text = "P1: 0  |  P2: 0";

        instructionText.text =
        "JUMPY JUMP\n\n" +
        "Collect swinging balls to score.\nFirst to 7 points wins.\n\n" +
        "Player 1: A / D to jump left / right\n" +
        "Player 2: Left / Right Arrow to jump left / right\n\n" +
        "Press ENTER to START";

        StartGame();
    }

    void UpdateScoreUI()
    {
        scoreText.text = "P1: " + p1Score + "  |  P2: " + p2Score;
    }

    public void SpawnNewBall()
    {
        // Destroy existing bls / anchors
        foreach (var b in GameObject.FindGameObjectsWithTag("Ball")) Destroy(b);
        foreach (var a in GameObject.FindGameObjectsWithTag("Anchor")) Destroy(a);

        // Spawn ranges (edit if play area changes)
        float xMin = -7f;
        float xMax = 7f;
        float yMin = 4f;
        float yMax = 6.5f;

        Vector3 spawnPos;

        int attempts = 0;
        do
        {
            float x = Random.Range(xMin, xMax);
            float y = Random.Range(yMin, yMax);
            spawnPos = new Vector3(x, y, 0);

            attempts++;
            if (attempts > 20) break;
        }
        while (Vector3.Distance(spawnPos, player1.position) < safeDistance
            || Vector3.Distance(spawnPos, player2.position) < safeDistance);

        float ropeLength = Random.Range(3f, 6.5f);


        GameObject newAnchor = Instantiate(anchorPrefab, spawnPos, Quaternion.identity);
        newAnchor.tag = "Anchor";

        GameObject newBall = Instantiate(ballPrefab, spawnPos + Vector3.down * ropeLength, Quaternion.identity);
        newBall.tag = "Ball";

        DistanceJoint2D joint = newBall.GetComponent<DistanceJoint2D>();
        joint.connectedBody = newAnchor.GetComponent<Rigidbody2D>();
        joint.distance = ropeLength;

        newBall.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-8f, 8f), 0f), ForceMode2D.Impulse);
    }
}
