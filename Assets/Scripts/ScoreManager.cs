using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public Transform player;
    public TextMeshProUGUI scoreText;

    private float startY;

    public int CurrentScore { get; private set; }

    void Start()
    {
        ResetScore();
    }

    void Update()
    {
        if (player == null || scoreText == null)
        {
            return;
        }

        float distance = Mathf.Max(0f, startY - player.position.y);
        CurrentScore = Mathf.FloorToInt(distance);

        scoreText.text = CurrentScore + "m";
    }

    public void ResetScore()
    {
        if (player != null)
        {
            startY = player.position.y;
        }

        CurrentScore = 0;

        if (scoreText != null)
        {
            scoreText.text = "0m";
        }
    }
}