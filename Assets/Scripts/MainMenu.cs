using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    public int maxLevel = 10;
    public void PlayGame()
    {
        int savedLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        int levelToLoad = Mathf.Clamp(savedLevel, 1, maxLevel);
        SceneManager.LoadScene("Level" + levelToLoad);
    }

    private void Dummy(){ SceneManager.LoadScene("Main");
    }

    public void LevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void Settings()
    {
        SceneManager.LoadScene("Settings");
    }

    public void ExitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
