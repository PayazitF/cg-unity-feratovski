using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private float timeLimit = 0f; // seconds; 0 means no limit
    [SerializeField] private AudioClip successClip;

    public float ElapsedTime { get; private set; }
    public float TimeLimit => timeLimit;
    public bool IsPlaying { get; private set; } = true;
    public bool TimerRunning { get; private set; }

    // Called by the intro camera when the flight ends, so the clock starts only when the player can drive.
    public void BeginRun()
    {
        TimerRunning = true;
    }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        if (resultPanel != null) resultPanel.SetActive(false);
    }

    void Update()
    {
        if (!IsPlaying || !TimerRunning) return;

        ElapsedTime += Time.deltaTime;
        if (timeLimit > 0f && ElapsedTime >= timeLimit)
            Fail("Time's up!");
    }

    public void ShowResult(int score, int stars, string message = "")
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        if (successClip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(successClip, Camera.main.transform.position);

        string starText = new string('*', stars) + new string('-', 3 - stars);
        resultText.text = $"{message}\nScore: {score}\nStars: {starText}\nTime: {ElapsedTime:F1} s";
        resultPanel.SetActive(true);
        Time.timeScale = 0f; // freeze physics and gameplay while the result screen is shown
    }

    public void Fail(string message)
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        resultText.text = $"{message}\nTry again!";
        resultPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit requested (does nothing in the editor).");
    }
}