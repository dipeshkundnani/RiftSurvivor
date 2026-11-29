using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    public Slider sfxSlider;
    public Slider musicSlider;
    public Toggle vibrationToggle;
    public Button closeButton;
    bool wired;

    void OnEnable()
    {
        sfxSlider.SetValueWithoutNotify(GameSettings.Sfx);
        musicSlider.SetValueWithoutNotify(GameSettings.Music);
        vibrationToggle.SetIsOnWithoutNotify(GameSettings.Vibration);
        if (wired) return;
        wired = true;
        sfxSlider.onValueChanged.AddListener(v => { GameSettings.Sfx = v; SoundManager.Play(Sfx.Click); });
        musicSlider.onValueChanged.AddListener(v => { GameSettings.Music = v; SoundManager.Refresh(); });
        vibrationToggle.onValueChanged.AddListener(v => { GameSettings.Vibration = v; });
        closeButton.onClick.AddListener(Close);
    }

    public void Open() { gameObject.SetActive(true); }

    public void Close()
    {
        GameSettings.Save();
        gameObject.SetActive(false);
    }
}