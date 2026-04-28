using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Game References")]
    public PlayerController playerController;
    public StageGenerator stageGenerator;
    public LineDrawer lineDrawer;
    public ScoreManager scoreManager;

    [Header("UI Panels")]
    public GameObject titlePanel;
    public GameObject settingsPanel;
    public GameObject gameHudPanel;
    public GameObject gameOverPanel;

    [Header("UI Texts")]
    public TextMeshProUGUI finalScoreText;

    private bool isPlaying = false;
    private bool isGameOver = false;

    public bool IsPlaying
    {
        get
        {
            return isPlaying && !isGameOver;
        }
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        ShowTitle();
    }

    public void ShowTitle()
    {
        Time.timeScale = 0f;

        isPlaying = false;
        isGameOver = false;

        if (titlePanel != null) titlePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (gameHudPanel != null) gameHudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (lineDrawer != null)
        {
            lineDrawer.ClearAllLines();
        }

        if (stageGenerator != null)
        {
            stageGenerator.ClearStage();
        }

        if (playerController != null)
        {
            playerController.ResetPlayer();
            playerController.ApplyCustomPlayerImage();
            playerController.SetPlayerVisualVisible(false);
        }

        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        isPlaying = true;
        isGameOver = false;

        if (titlePanel != null) titlePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (gameHudPanel != null) gameHudPanel.SetActive(true);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (lineDrawer != null)
        {
            lineDrawer.ClearAllLines();
        }

        if (stageGenerator != null)
        {
            stageGenerator.ClearStage();
        }

        if (playerController != null)
        {
            playerController.ResetPlayer();
            playerController.ApplyCustomPlayerImage();
            playerController.SetPlayerVisualVisible(true);
        }

        if (scoreManager != null)
        {
            scoreManager.ResetScore();
        }

        if (stageGenerator != null)
        {
            stageGenerator.StartStage();
        }
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        isPlaying = false;

        Time.timeScale = 0f;

        if (gameHudPanel != null) gameHudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (playerController != null)
        {
            playerController.SetPlayerVisualVisible(true);
        }

        if (finalScoreText != null && scoreManager != null)
        {
            finalScoreText.text = "Score: " + scoreManager.CurrentScore + "m";
        }
    }

    public void Retry()
    {
        StartGame();
    }

    public void OpenSettings()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        if (gameHudPanel != null) gameHudPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (playerController != null)
        {
            playerController.SetPlayerVisualVisible(false);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (titlePanel != null) titlePanel.SetActive(true);

        if (playerController != null)
        {
            playerController.SetPlayerVisualVisible(false);
        }
    }
}