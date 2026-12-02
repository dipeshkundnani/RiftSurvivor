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
    public Sprite goldButtonSprite;

    [Header("HUD Button")]
    public Button vaultButton;
    public Image vaultCooldownFill;
    public TMP_Text vaultButtonText;

    public bool IsOpen { get; private set; }
    public System.Action OnClosed;

    readonly List<GameObject> spawned = new List<GameObject>();
    TMP_Text doneLabel;

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
        if (rotateButton != null) rotateButton.gameObject.SetActive(false);
        if (cancelButton != null) cancelButton.gameObject.SetActive(false);
        if (doneButton != null) doneLabel = doneButton.GetComponentInChildren<TMP_Text>(true);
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
        if (inv == null || gridRoot == null) return;

        var weapons = inv.Owned(SkillKind.Weapon);
        var magics = inv.Owned(SkillKind.Magic);

        if (infoText != null)
            infoText.text = "SKILL VAULT";

        if (readoutText != null)
        {
            var activeDef = SkillLibrary.Get(inv.ActiveWeapon);
            string pendingName = inv.HasPendingCast ? SkillLibrary.Get(inv.PendingCast).name : "None";
            readoutText.text = "Active Weapon: <color=#FFC24A>" + (activeDef != null ? activeDef.name : "None") + "</color>"
                             + "     |     Queued Magic: <color=#19E6FF>" + pendingName + "</color>";
        }

        if (doneLabel != null)
            doneLabel.text = inv.HasPendingCast ? "CAST & RESUME" : "RESUME";

        // 2-Column Landscape Layout: Left = Weapons, Right = Magic Skills
        float colW = 580f;
        float colX = 305f;
        float headerY = 205f;
        float startY = 125f;
        float rowH = 126f;
        float gap = 16f;

        MakeText(gridRoot, "WEAPONS", new Vector2(-colX, headerY), new Vector2(colW, 44f), 32,
            new Color32(255, 194, 74, 255), TextAlignmentOptions.Left, spawned);
        MakeText(gridRoot, "MAGIC SKILLS", new Vector2(colX, headerY), new Vector2(colW, 44f), 32,
            new Color32(25, 230, 255, 255), TextAlignmentOptions.Left, spawned);

        for (int i = 0; i < weapons.Count; i++)
            SpawnCard(weapons[i], inv, new Vector2(-colX, startY - i * (rowH + gap)), colW, rowH);

        if (magics.Count == 0)
        {
            var empty = MakeImage("EmptyMagic", gridRoot, new Vector2(colX, startY), new Vector2(colW, rowH),
                new Color(0.10f, 0.16f, 0.28f, 0.7f), cellSprite, true);
            spawned.Add(empty.gameObject);
            MakeText(empty.rectTransform, "Level up to unlock Magic Skills!", Vector2.zero, new Vector2(colW - 40f, 60f),
                26, new Color(0.75f, 0.82f, 0.95f, 0.85f), TextAlignmentOptions.Center, null);
        }
        else
        {
            for (int i = 0; i < magics.Count; i++)
                SpawnCard(magics[i], inv, new Vector2(colX, startY - i * (rowH + gap)), colW, rowH);
        }
    }

    void SpawnCard(SkillId id, VaultInventory inv, Vector2 pos, float w, float h)
    {
        var def = SkillLibrary.Get(id);
        int lv = inv.Level(id);

        var card = MakeImage("SkillCard_" + def.name, gridRoot, pos, new Vector2(w, h),
            new Color(0.11f, 0.18f, 0.31f, 0.96f), cellSprite, true);
        spawned.Add(card.gameObject);

        // Left accent strip
        MakeImage("Accent", card.rectTransform, new Vector2(-w * 0.5f + 10f, 0f), new Vector2(10f, h - 20f),
            def.color, null, false);

        float textW = w - 215f;
        float textX = -w * 0.5f + 30f + textW * 0.5f;

        MakeText(card.rectTransform, def.name + "  <color=#FFC24A>Lv " + lv + "</color>",
            new Vector2(textX, 24f), new Vector2(textW, 42f), 30, Color.white, TextAlignmentOptions.Left, null);
        MakeText(card.rectTransform, SkillLibrary.Describe(id, lv),
            new Vector2(textX, -22f), new Vector2(textW, 46f), 22,
            new Color32(215, 228, 248, 255), TextAlignmentOptions.Left, null);

        string btnLabel;
        bool interactable;
        Sprite btnSpr;
        Color btnTint = Color.white;

        if (def.kind == SkillKind.Weapon)
        {
            bool equipped = inv.ActiveWeapon == id;
            btnLabel = equipped ? "EQUIPPED" : "EQUIP";
            interactable = !equipped;
            btnSpr = equipped ? (goldButtonSprite != null ? goldButtonSprite : cellSprite) : (buttonSprite != null ? buttonSprite : cellSprite);
            if (buttonSprite == null && !equipped) btnTint = new Color(0.22f, 0.62f, 0.36f, 1f);
        }
        else
        {
            bool queued = inv.HasPendingCast && inv.PendingCast == id;
            bool ready = inv.MagicReady(id);
            if (queued)
            {
                btnLabel = "QUEUED";
                interactable = false;
                btnSpr = goldButtonSprite != null ? goldButtonSprite : cellSprite;
            }
            else if (ready)
            {
                btnLabel = "CAST";
                interactable = true;
                btnSpr = buttonSprite != null ? buttonSprite : cellSprite;
                if (buttonSprite == null) btnTint = new Color(0.2f, 0.65f, 0.95f, 1f);
            }
            else
            {
                btnLabel = Mathf.CeilToInt(inv.MagicCooldownRemaining(id)) + "s";
                interactable = false;
                btnSpr = cellSprite;
                btnTint = new Color(0.25f, 0.30f, 0.40f, 1f);
            }
        }

        var btnImg = MakeImage("ActionBtn", card.rectTransform, new Vector2(w * 0.5f - 96f, 0f),
            new Vector2(158f, 76f), btnTint, btnSpr, true);
        var btn = btnImg.gameObject.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.interactable = interactable;
        MakeText(btnImg.rectTransform, btnLabel, Vector2.zero, new Vector2(150f, 70f), 25,
            Color.white, TextAlignmentOptions.Center, null);

        btn.onClick.AddListener(() =>
        {
            if (def.kind == SkillKind.Weapon) inv.SetActiveWeapon(id);
            else inv.QueueCast(id);
            SoundManager.Play(Sfx.Click);
            Refresh();
        });
    }

    Image MakeImage(string objName, RectTransform parent, Vector2 pos, Vector2 size, Color color, Sprite sprite, bool sliced)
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
        img.type = (sprite != null && sliced) ? Image.Type.Sliced : Image.Type.Simple;
        img.color = color;
        return img;
    }

    void MakeText(RectTransform parent, string text, Vector2 pos, Vector2 size, float fontSize, Color color, TextAlignmentOptions align, List<GameObject> track)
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
        if (track != null) track.Add(go);
    }
}
