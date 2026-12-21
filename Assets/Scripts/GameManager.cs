using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Remove this line if using legacy Text

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int totalToWin = 5;
    private int collected = 0;
    private bool gameOver = false;

    [Header("UI")]
    public TMP_Text scoreText;     // e.g. "0 / 5"
    public GameObject winPanel;    // Panel saying "YOU WIN!"
    public GameObject diedPanel;   // Panel saying "YOU DIED!"

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        UpdateUI();

        if (winPanel != null) winPanel.SetActive(false);
        if (diedPanel != null) diedPanel.SetActive(false);
    }

    public void AddCollectible()
    {
        if (gameOver) return;

        collected++;
        UpdateUI();

        if (collected >= totalToWin)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        if (gameOver) return;

        gameOver = true;

        if (diedPanel != null) diedPanel.SetActive(false);

        if (winPanel != null)
        {
            winPanel.transform.SetAsLastSibling();
            winPanel.SetActive(true);
        }

        Time.timeScale = 0f; // Pause game
    }

    public void PlayerDied()
    {
        if (gameOver) return;

        gameOver = true;

        if (winPanel != null) winPanel.SetActive(false);

        if (diedPanel != null)
        {
            diedPanel.transform.SetAsLastSibling();
            diedPanel.SetActive(true);
        }

        Time.timeScale = 0f; // Pause game
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = collected + " / " + totalToWin;
    }
}