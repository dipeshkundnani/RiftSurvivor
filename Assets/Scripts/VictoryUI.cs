using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryUI : MonoBehaviour
{
    public static VictoryUI Instance;
    public GameObject panel;
    public TMP_Text statsText;

    void Awake()
    {
        Instance = this;
        if (panel != null) panel.SetActive(false);
    }

    public void Show()
    {
        var spawner = FindFirstObjectByType<WaveSpawner>();
        int secs = spawner != null ? (int)spawner.Elapsed : 0;
        int lv = PlayerLevel.Instance != null ? PlayerLevel.Instance.level : 1;
        statsText.text = "Time  " + (secs / 60).ToString("00") + ":" + (secs % 60).ToString("00") + "\nLevel  " + lv;
        if (PlayerHealth.Instance != null) PlayerHealth.Instance.Win();
        panel.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}