using UnityEngine;

public class LevelManager : MonoBehaviour
{

    public static LevelManager instance;
    public GameObject winPanel;
    public int enemiesAlive = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        winPanel.SetActive(false);
    }

    public void RegisterEnemy()
    {
        enemiesAlive++;
    }

    public void EnemyKilled()
    {
        enemiesAlive--;
        if (enemiesAlive <= 0)
        {
            LevelWon();
        }
    }

    private void LevelWon()
    {
        winPanel.SetActive(true);
        GameManager.instance.pauseButton.SetActive(false);
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.canControl = false;
        }
        GameManager.instance.joystickBG.SetActive(false);
        GameManager.instance.ShootButton.SetActive(false);
        AchievementManager.instance.CheckAchievements();
        int highestUnlocked = PlayerPrefs.GetInt("CurrentLevel", 1);
        string currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        int currentLevelNumber = int.Parse(currentScene.Replace("Level", ""));
        if (currentLevelNumber >= highestUnlocked)
        {
            PlayerPrefs.SetInt("CurrentLevel", currentLevelNumber + 1);
        }
    }
}
