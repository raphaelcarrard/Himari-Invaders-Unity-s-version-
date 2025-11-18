using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{

    public Button[] levelButtons;

    void Start()
    {
        int unlockedLevel = PlayerPrefs.GetInt("CurrentLevel", 1);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;
            Button btn = levelButtons[i];
            if (levelNumber <= unlockedLevel)
            {
                btn.interactable = true;
                var colors = btn.colors;
                colors.normalColor = Color.white;
                btn.colors = colors;
                btn.onClick.AddListener(() => LoadLevel(levelNumber));
            }
            else
            {
                btn.interactable = false;
                var colors = btn.colors;
                colors.normalColor = new Color(0.5f, 0.5f, 0.5f);
                btn.colors = colors;
            }
        }
    }

    void LoadLevel(int levelNum)
    {
        SceneManager.LoadScene("Level" + levelNum);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
