using UnityEngine;
using UnityEngine.SceneManagement;
using UnityStandardAssets.CrossPlatformInput;

public class PauseManager : MonoBehaviour
{

    public static bool isPaused = false;
    public GameObject pausePanel;

    void Start()
    {
        pausePanel.SetActive(false);
    }

    public void PauseGame()
    {
        isPaused = true;
        GameManager.instance.pauseButton.SetActive(false);
        GameManager.instance.joystickBG.SetActive(false);
        GameManager.instance.ShootButton.SetActive(false);
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.canControl = false;
            CrossPlatformInputManager.SetButtonUp("Fire1");
        }
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        GameManager.instance.pauseButton.SetActive(true);
        GameManager.instance.joystickBG.SetActive(true);
        GameManager.instance.ShootButton.SetActive(true);
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.canControl = true;
            CrossPlatformInputManager.SetButtonUp("Fire1");
        }
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
