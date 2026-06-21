using UnityEngine;
using UnityEngine.SceneManagement;

// Hoofdmenu — knoppen starten het spel of sluiten de applicatie
public class MainMenuManager : MonoBehaviour
{
    public void OnPlayButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }
}
