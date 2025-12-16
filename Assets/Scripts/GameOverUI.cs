using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject gameOverPanel;
    public string menuSceneName = "GameOverPlanel";
    public string gameSceneName = "lvl 1";

    void Start()
    {
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f; // säkerställ att spelet inte är pausat
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f; // pausa spelet
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
