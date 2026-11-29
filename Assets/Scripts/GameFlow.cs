using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameFlow : MonoBehaviour
{
    public static GameFlow Instance;
    public GameObject pausePanel;
    public SettingsUI settings;
    public string menuScene = "MainMenu";
    bool paused;

    void Awake()
    {
        Instance = this;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.escapeKey.wasPressedThisFrame)
        {
            if (paused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        if (paused || Time.timeScale == 0f) return;
        var ph = PlayerHealth.Instance;
        if (ph != null && ph.IsDead) return;
        var level = PlayerLevel.Instance;
        if (level != null)
        {
            var move = level.GetComponent<PlayerMove3D>();
            if (move != null) move.SetInput(Vector2.zero);
        }
        paused = true;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (!paused) return;
        paused = false;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void OpenSettings() { settings.Open(); }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}