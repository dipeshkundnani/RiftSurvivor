using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HomeStats : MonoBehaviour
{
    public TMP_Text statsText;
    public Button kaelButton;
    public Button lyraButton;

    void Start()
    {
        kaelButton.onClick.AddListener(() => Pick(0));
        lyraButton.onClick.AddListener(() => Pick(1));
        Refresh();
        InvokeRepeating("Refresh", 0.5f, 0.5f);
    }

    void Pick(int h)
    {
        SaveManager.Data.hero = h;
        SaveManager.Save();
        Refresh();
    }

    public void Refresh()
    {
        var d = SaveManager.Data;
        int s = d.bestSeconds;
        statsText.text = "GEMS  " + d.shards + "     BEST  " + (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        Highlight(kaelButton, d.hero == 0);
        Highlight(lyraButton, d.hero == 1);
    }

    static void Highlight(Button b, bool on)
    {
        var img = b.GetComponent<Image>();
        if (img != null) img.color = on ? Color.white : new Color(0.55f, 0.55f, 0.55f, 1f);
        var label = b.GetComponentInChildren<TMP_Text>();
        if (label != null) label.color = on ? new Color32(255, 194, 74, 255) : new Color32(244, 248, 255, 255);
    }
}