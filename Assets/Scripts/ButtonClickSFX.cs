using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSFX : MonoBehaviour
{

    public AudioClip clickSFX;

    void Start()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(() =>
            {
                AudioManager.instance.PlaySFX(clickSFX);
            });
        }
    }
}
