using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class GameManager : MonoBehaviour
{

    public static GameManager instance {  get; private set; }
    public int lives = 3;
    public LivesUI livesUI;
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    public bool isGameOver = false;
    public AudioClip HurtSFX;
    public GameObject pauseButton;
    public GameObject joystickBG;
    public GameObject ShootButton;
    UIManager uiManager;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        uiManager = FindFirstObjectByType<UIManager>();
        livesUI.UpdateHearts(lives);
        SpawnPlayer();
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.canControl = true;
            CrossPlatformInputManager.SetButtonUp("Fire1");
        }
    }

    public void PlayerHit()
    {
        lives--;
        livesUI.UpdateHearts(lives);
        AudioManager.instance.PlaySFX(HurtSFX);
        if (lives <= 0)
        {
            GameOver();
        }
    }

    void SpawnPlayer()
    {
        if (playerPrefab != null && playerSpawnPoint != null)
        {
            Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
        }
    }

    void GameOver()
    {
        isGameOver = true;
        uiManager.ShowGameOver();
        pauseButton.SetActive(false);
        joystickBG.SetActive(false);
        ShootButton.SetActive(false);
        DisableEnemies();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            Destroy(player);
        }
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
    }

    void DisableEnemies()
    {
        EnemyManager[] em = FindObjectsOfType<EnemyManager>();
        foreach(EnemyManager enemy in em)
        {
            enemy.enabled = false;
        }
        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (Enemy e in enemies)
        {
            e.enabled = false;
        }
    }
}
