using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : Singleton<SceneManager>
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject diePanel;

    private void Start()
    {
        Time.timeScale = 1f;
    }

    public void PlayGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    public void QuitGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuScene");
    }

    public void PauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void DieGame()
    {
        diePanel.SetActive(true);
        Time.timeScale = 0f;
        PlayerPrefs.SetInt("Money", PlayerPrefs.GetInt("Money",0) + GamePlayManager.Instance.coinInMatch);
        if (GamePlayManager.Instance.score > PlayerPrefs.GetInt("Highscore", 0))
        {
            PlayerPrefs.SetInt("Highscore", GamePlayManager.Instance.score);
        }
    }
}
