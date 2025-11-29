using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI")]
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text highScoreText;
    public Button restartButton;

    private int score = 0;
    private int highScore = 0;
    private bool isGameOver = false;
    private bool hasGameStarted = false;

    void Awake()
    {
        // Đảm bảo singleton
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        Time.timeScale = 1f; // Đảm bảo game không bị pause khi restart

        gameOverPanel.SetActive(false);
        score = 0;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateScoreUI();

        isGameOver = false;
        hasGameStarted = false;
    }

    public void IncreaseScore()
    {
        if (isGameOver) return;

        score++;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        Debug.Log("Game Over");

        // Hiện panel Game Over
        gameOverPanel.SetActive(true);

        // Cập nhật điểm cao
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        highScoreText.text = "Best: " + highScore;

        // Delay Time.timeScale để hiệu ứng được phát hoàn chỉnh
        Invoke(nameof(StopGame), 0f);
    }

    private void StopGame()
    {
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    // ✅ Bổ sung để các script khác biết game đã bắt đầu
    public void SetGameStarted()
    {
        hasGameStarted = true;
    }

    public bool HasGameStarted()
    {
        return hasGameStarted;
    }
}
