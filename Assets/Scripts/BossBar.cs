using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossBar : MonoBehaviour
{
    public static BossBar Instance;
    public GameObject root;
    public Image fill;
    public TMP_Text nameText;
    EnemyHealth target;

    void Awake()
    {
        Instance = this;
        if (root != null) root.SetActive(false);
    }

    public void Show(string title, EnemyHealth t)
    {
        target = t;
        nameText.text = title;
        root.SetActive(true);
        Refresh();
    }

    void Update()
    {
        if (target == null)
        {
            if (root.activeSelf) root.SetActive(false);
            return;
        }
        Refresh();
    }

    void Refresh()
    {
        fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(target.HealthFraction), 1f);
    }
}