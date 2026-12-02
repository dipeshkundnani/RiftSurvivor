using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class VaultUI : MonoBehaviour
{
    public GameObject panel;
    public RectTransform gridRoot;
    public TMP_Text infoText;
    public TMP_Text readoutText;
    public Button rotateButton;
    public Button cancelButton;
    public Button doneButton;
    public Sprite cellSprite;
    public Sprite buttonSprite;

    [Header("HUD Button")]
    public Button vaultButton;
    public Image vaultCooldownFill;
    public TMP_Text vaultButtonText;

    public bool IsOpen { get; private set; }
    public System.Action OnClosed;

    readonly List<GameObject> spawned = new List<GameObject>();

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (rotateButton != null) rotateButton.gameObject.SetActive(false);
        if (cancelButton != null) cancelButton.gameObject.SetActive(false);
    }

    void Start()
    {
        if (doneButton != null) doneButton.onClick.AddListener(Close);
        if (vaultButton != null) vaultButton.onClick.AddListener(Open);
    }

    void Update()
    {
        var inv = VaultInventory.Instance;
        if (vaultButton != null && inv != null)
        {
            bool ready = inv.CanOpen && !IsOpen;
            vaultButton.interactable = ready;
            if (vaultCooldownFill != null)
                vaultCooldownFill.fillAmount = 1f - Mathf.Clamp01(inv.OpenCooldownRemaining / inv.openCooldown);
            if (vaultButtonText != null)
                vaultButtonText.text = inv.CanOpen ? "VAULT" : Mathf.CeilToInt(inv.OpenCooldownRemaining) + "s";
        }

        #if UNITY_EDITOR
        var k = Keyboard.current;
        if (k != null && k.vKey.wasPressedThisFrame)
        {
            if (IsOpen) Close();
            else Open();
        }
        #endif
    }

    public void Open()
    {
        if (IsOpen || Time.timeScale == 0f) return;
        var ph = PlayerHealth.Instance;
        if (ph != null && ph.IsDead) return;
        var inv = VaultInventory.Instance;
        if (inv == null || !inv.CanOpen) return;

        var level = PlayerLevel.Instance;
        if (level != null)
        {
            var move = level.GetComponent<PlayerMove3D>();
            if (move != null) move.SetInput(Vector2.zero);
        }

        IsOpen = true;
        if (panel != null) panel.SetActive(true);
        Time.timeScale = 0f;
        SoundManager.Play(Sfx.Click);
        Refresh();
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        if (panel != null) panel.SetActive(false);
        Time.timeScale = 1f;

        var inv = VaultInventory.Instance;
        if (inv != null) inv.StartOpenCooldown();
        if (SkillCombat.Instance != null) SkillCombat.Instance.TryCastPending();
        if (OnClosed != null) OnClosed();
    }

    void Refresh()
    {
        foreach (var o in spawned)
            if (o != null) Destroy(o);
        spawned.Clear();

        var inv = VaultInventory.Instance;
        if (inv == null) return;

        var weapons = inv.Owned(SkillKind.Weapon);
        var magics = inv.Owned(SkillKind.Magic);

        if (infoText != null)
            infoText.text = "EQUIP A WEAPON  |  CAST A READY MAGIC SKILL ON CLOSE";

        if (readoutText != null)
        {
            var activeDef = SkillLibrary.Get(inv.ActiveWeapon);
            string pendingName = inv.HasPendingCast ? SkillLibrary.Get(inv.PendingCast).name : "None";
            readoutText.text = "Active Weapon: " + (activeDef != null ? activeDef.name : "None")
                             + "     Queued Magic: " + pendingName;
        }

        var entries = new List<SkillId>();
        foreach (var w in weapons) entries.Add(w);
        foreach (var m in magics) entries.Add(m);

        float rowW = 920f;
        float rowH = 115f;
        float gap = 14f;
        int n = entries.Count;

        for (int i = 0; i < n; i++)
        {
            SkillId id = entries[i];
            var def = SkillLibrary.Get(id);
            int lv = inv.Level(id);
            float y = ((n - 1) * 0.5f - i) * (rowH + gap);

            var row = MakeImage("SkillRow", gridRoot, new Vector2(0f, y), new Vector2(rowW, rowH),
                new Color(0.12f, 0.19f, 0.32f, 0.95f), cellSprite);
            spawned.Add(row.gameObject);

            float textW = rowW - 280f;
            float textX = -rowW * 0.5f + 24f + textW * 0.5f;
            string kindTag = def.kind == SkillKind.Weapon ? "[WEAPON] " : "[MAGIC] ";
            MakeText(row.rectTransform, kindTag + def.name + "   Lv " + lv,
                new Vector2(textX, 22f), new Vector2(textW, 44f), 32, def.color, TextAlignmentOptions.Left);
            MakeText(row.rectTransform, SkillLibrary.Describe(id, lv),
                new Vector2(textX, -22f), new Vector2(textW, 40f), 24,
                new Color32(244, 248, 255, 255), TextAlignmentOptions.Left);

            Sprite btnSpr = buttonSprite != null ? buttonSprite : cellSprite;
            string btnLabel;
            bool interactable;
            Color btnColor;

            if (def.kind == SkillKind.Weapon)
            {
                bool equipped = inv.ActiveWeapon == id;
                btnLabel = equipped ? "EQUIPPED" : "EQUIP";
                interactable = !equipped;
                btnColor = equipped ? new Color(0.95f, 0.72f, 0.25f, 1f) : new Color(0.22f, 0.62f, 0.36f, 1f);
            }
            else
            {
                bool queued = inv.HasPendingCast && inv.PendingCast == id;
                bool ready = inv.MagicReady(id);
                if (queued)
                {
                    btnLabel = "QUEUED";
                    interactable = false;
                    btnColor = new Color(0.95f, 0.72f, 0.25f, 1f);
                }
                else if (ready)
                {
                    btnLabel = "CAST";
                    interactable = true;
                    btnColor = new Color(0.2f, 0.65f, 0.95f, 1f);
                }
                else
                {
                    btnLabel = Mathf.CeilToInt(inv.MagicCooldownRemaining(id)) + "s";
                    interactable = false;
                    btnColor = new Color(0.3f, 0.34f, 0.42f, 1f);
                }
            }

            var btnImg = MakeImage("ActionBtn", row.rectTransform, new Vector2(rowW * 0.5f - 130f, 0f),
                new Vector2(210f, 78f), btnColor, btnSpr);
            var btn = btnImg.gameObject.AddComponent<Button>();
            btn.targetGraphic = btnImg;
            btn.interactable = interactable;
            MakeText(btnImg.rectTransform, btnLabel, Vector2.zero, new Vector2(210f, 78f), 28,
                Color.white, TextAlignmentOptions.Center);

            SkillId captured = id;
            SkillKind capturedKind = def.kind;
            btn.onClick.AddListener(() =>
            {
                if (capturedKind == SkillKind.Weapon) inv.SetActiveWeapon(captured);
                else inv.QueueCast(captured);
                SoundManager.Play(Sfx.Click);
                Refresh();
            });
        }
    }

    Image MakeImage(string objName, RectTransform parent, Vector2 pos, Vector2 size, Color color, Sprite sprite)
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
        img.type = sprite != null ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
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
