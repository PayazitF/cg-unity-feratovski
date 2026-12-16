using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstLevelScene = "Level1";
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject controlsPanel;

    void Start()
    {
        // Make sure the game is not left frozen after coming back from a level.
        Time.timeScale = 1f;
        ShowMain();
    }

    public void StartGame()
    {
        SceneManager.LoadScene(firstLevelScene);
    }

    public void ShowControls()
    {
        mainPanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void ShowMain()
    {
        controlsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit requested (does nothing in the editor).");
    }
}