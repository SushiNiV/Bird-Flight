using UnityEngine;
using UnityEngine.UI;

public class VolumeToggle : MonoBehaviour
{
    [Header("UI References")]
    public Image buttonImage;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    public void ToggleMute()
    {
        if (AudioListener.volume > 0)
        {
            AudioListener.volume = 0f;
            buttonImage.sprite = soundOffSprite;
        }
        else
        {
            AudioListener.volume = 1f;
            buttonImage.sprite = soundOnSprite;
        }
    }
}