using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    public void NextLevel()
    {
        int nextLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        SceneManager.LoadScene("Level" + nextLevel);
    }

    public void LevelSelect()
    {
        SceneManager.LoadScene("LevelSelect");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void WinGame()
    {
        SceneManager.LoadScene("WinScreen");
    }
}
