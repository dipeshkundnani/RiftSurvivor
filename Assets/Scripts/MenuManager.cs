using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button playButton;
    public Button settingsButton;
    public Button privacyButton;
    public Button sanctuaryButton;
    public SanctuaryUI sanctuary;
    public SettingsUI settings;
    public string gameScene = "Game";
    public string privacyUrl = "https://example.com/privacy";

    void Start()
    {
        Time.timeScale = 1f;
        playButton.onClick.AddListener(() => SceneManager.LoadScene(gameScene));
        settingsButton.onClick.AddListener(() => settings.Open());
        privacyButton.onClick.AddListener(() => Application.OpenURL(privacyUrl));
        sanctuaryButton.onClick.AddListener(() => sanctuary.Open());        
    }
}