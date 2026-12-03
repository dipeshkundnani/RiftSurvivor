using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerLevel : MonoBehaviour
{
    public static PlayerLevel Instance;
    public int level = 1;
    public float magnetRange = 5f;
    public Image xpFill;
    public TMP_Text levelText;
    public LevelUpUI levelUpUI;

    int xp;
    int pending;

    void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    int XpNeeded() { return 10 + 5 * (level - 1); }

    public void AddXP(int amount)
    {
        xp += amount;
        while (xp >= XpNeeded())
        {
            xp -= XpNeeded();
            level++;
            pending++;
        }
        UpdateUI();
        if (pending > 0 && levelUpUI != null && !levelUpUI.IsOpen) OpenNext();
    }

    void OpenNext()
    {
        pending--;
        levelUpUI.Open();
    }

    public void OnCardChosen()
    {
        if (pending > 0) OpenNext();
    }

    void UpdateUI()
    {
        if (xpFill != null)
            xpFill.rectTransform.anchorMax = new Vector2((float)xp / XpNeeded(), 1f);
        if (levelText != null) levelText.text = "Lv " + level;
    }
}