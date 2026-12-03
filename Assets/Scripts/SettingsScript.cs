using UnityEngine;
using UnityEngine.UI;

public class SettingsScript : MonoBehaviour
{
    public Slider slider;
    void Start()
    {
        slider.value = AudioListener.volume;
        slider.onValueChanged.AddListener(SetVolume);
    }
    public void SetVolume(float value)
    {
        AudioListener.volume = value;
    }
}
