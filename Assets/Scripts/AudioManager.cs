using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager instance;
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip backgroundMusic;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        ApplySettings();
        if (!musicSource.isPlaying)
        {
            musicSource.loop = true;
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (PlayerPrefs.GetInt("SFXOn", 1) == 1 && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void ApplySettings()
    {
        bool musicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        if (!musicOn)
        {
            musicSource.Stop();
        }
        else
        {
            musicSource.Play();
        }
        bool sfxOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;
        sfxSource.mute = !sfxOn;
    }
}
