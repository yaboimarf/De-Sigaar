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
    public void GoToMainMenuScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    public void GoToGameScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Prototype1");
    }
    public void Quit()
    {
        Application.Quit();
    }

}
