using UnityEngine;

public class MenuScript : MonoBehaviour
{
    public GameObject settingsMenu;
    public GameObject mainMenu;
    public void ButtonPressed()
    {
        Debug.Log("Button Pressed");
    } 
    public void OpenSettings()
    {
        settingsMenu.SetActive(true);
        mainMenu.SetActive(false);
    }
    public void CloseSettings()
    {
        settingsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }
}
