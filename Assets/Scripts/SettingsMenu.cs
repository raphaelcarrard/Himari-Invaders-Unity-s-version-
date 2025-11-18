using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SettingsMenu : MonoBehaviour
{

    public Toggle musicToggle;
    public Toggle sfxToggle;
    public Button resetProgressButton;
    public Button backButton;

    void Start()
    {
        musicToggle.isOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        sfxToggle.isOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;
        musicToggle.onValueChanged.AddListener(OnMusicToggle);
        sfxToggle.onValueChanged.AddListener(OnSFXToggle);
        resetProgressButton.onClick.AddListener(ResetProgress);
        backButton.onClick.AddListener(BackToMenu);
    }

    public void OnMusicToggle(bool isOn)
    {
        PlayerPrefs.SetInt("MusicOn", isOn ? 1 : 0);
        AudioManager.instance.ApplySettings();
    }

    void OnSFXToggle(bool isOn)
    {
        PlayerPrefs.SetInt("SFXOn", isOn ? 1 : 0);
    }

    void ResetProgress()
    {
        PlayerPrefs.DeleteKey("CurrentLevel");
        PlayerPrefs.SetInt("CurrentLevel", 1);
    }

    void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
