using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenButton : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
