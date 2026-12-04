using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Rendering;


public class SettingsScript : MonoBehaviour
{
    public TMP_Text VolumeProcent;
    public AudioSource audioSource;
    public void VolumeUp()
    {
        audioSource.volume += 0.05f;
        audioSource.volume = Mathf.Clamp01(audioSource.volume);
        VolumeText();
    }
    public void VolumeDown()
    {
        audioSource.volume -= 0.05f;
        audioSource.volume = Mathf.Clamp01(audioSource.volume);
        VolumeText();
    }
    public void VolumeText()
    {
        int percentage = Mathf.RoundToInt(audioSource.volume * 100);
        VolumeProcent.text = percentage + "%";
    }
}
