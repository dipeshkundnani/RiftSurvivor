using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SanctuaryUI : MonoBehaviour
{
    public GameObject panel;
    public RectTransform listRoot;
    public TMP_Text shardsText;
    public Button closeButton;
    public Sprite rowSprite;
    public Sprite buttonSprite;
    readonly List<GameObject> spawned = new List<GameObject>();

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Start()
    {
        closeButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        panel.SetActive(true);
        Refresh();
    }

    void Close()
    {
        panel.SetActive(false);
    }

    void Refresh()
    {
        foreach (var o in spawned)
            if (o != null) Destroy(o);
        spawned.Clear();

        var d = SaveManager.Data;
        shardsText.text = "GEMS  " + d.shards;

        float rowH = 170f;
        float gap = 16f;
        int n = MetaUpgrades.All.Length;

        for (int i = 0; i < n; i++)
        {
            var def = MetaUpgrades.All[i];
            int lv = MetaUpgrades.Get(def.id);
            bool maxed = lv >= def.maxLevel;
            int cost = MetaUpgrades.Cost(def, lv);
            float y = ((n - 1) * 0.5f - i) * (rowH + gap);

            var row = MakeImage("Row", listRoot, new Vector2(0f, y), new Vector2(940f, rowH), rowSprite);
            spawned.Add(row.gameObject);

            string title = def.name;
            if (def.maxLevel > 1) title += "   Lv " + lv + "/" + def.maxLevel;
            else if (maxed) title += "   OWNED";

            MakeText(row.rectTransform, title, new Vector2(-170f, 36f), new Vector2(560f, 60f), 44,
                new Color32(255, 194, 74, 255), TextAlignmentOptions.Left);
            MakeText(row.rectTransform, def.desc, new Vector2(-170f, -30f), new Vector2(560f, 60f), 32,
                new Color32(244, 248, 255, 255), TextAlignmentOptions.Left);

            var buy = MakeImage("Buy", row.rectTransform, new Vector2(330f, 0f), new Vector2(240f, 110f), buttonSprite);
            var b = buy.gameObject.AddComponent<Button>();
            b.targetGraphic = buy;
            b.interactable = !maxed && d.shards >= cost;
            MakeText(buy.rectTransform, maxed ? "MAX" : "BUY " + cost, Vector2.zero, new Vector2(240f, 110f), 40,
                Color.white, TextAlignmentOptions.Center);

            var captured = def;
            b.onClick.AddListener(() =>
            {
                if (MetaUpgrades.TryBuy(captured))
                {
                    SoundManager.Play(Sfx.Place);
                    Refresh();
                }
            });
        }
    }

    Image MakeImage(string objName, RectTransform parent, Vector2 pos, Vector2 size, Sprite sprite)
    {
        var go = new GameObject(objName, typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        return img;
    }

    void MakeText(RectTransform parent, string text, Vector2 pos, Vector2 size, float fontSize, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject("Text", typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.fontStyle = FontStyles.Bold;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
    }
}