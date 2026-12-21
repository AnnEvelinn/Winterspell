using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public Transform player;
    public float fallLimitY = -10f; // Adjust to sit just below your lowest platform

    private bool isGameOver = false;

    void Update()
    {
        if (!isGameOver && player != null && player.position.y < fallLimitY)
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f; // Pause the game
    }

    public void RetryGame()
    {
        Time.timeScale = 1f; // Unpause before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}