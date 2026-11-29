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
    public float cellSize = 150f;
    public float spacing = 8f;

    public bool IsOpen { get; private set; }
    public System.Action OnClosed;

    RelicDef held;
    bool heldRotated;
    PlacedRelic origin;
    RelicDef pendingNew;
    string notice = "";
    readonly List<GameObject> spawned = new List<GameObject>();

    VaultGrid Grid { get { return VaultManager.Instance.Grid; } }
    float Step { get { return cellSize + spacing; } }

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Start()
    {
        rotateButton.onClick.AddListener(Rotate);
        cancelButton.onClick.AddListener(Cancel);
        doneButton.onClick.AddListener(Done);
    }

    #if UNITY_EDITOR
    void Update()
    {
        if (IsOpen) return;
        var k = Keyboard.current;
        if (k != null && k.vKey.wasPressedThisFrame) OpenTest();
    }
    #endif

    public void OpenTest()
    {
        if (Time.timeScale == 0f) return;
        RelicDef next = null;
        foreach (var d in RelicLibrary.All)
        {
            if (!Grid.Has(d.id))
            {
                next = d;
                break;
            }
        }
        OpenWithRelic(next);
    }

    public void OpenWithRelic(RelicDef def)
    {
        var level = PlayerLevel.Instance;
        if (level != null)
        {
            var move = level.GetComponent<PlayerMove3D>();
            if (move != null) move.SetInput(Vector2.zero);
        }

        held = def;
        heldRotated = false;
        origin = null;
        pendingNew = null;
        notice = "";
        IsOpen = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        Refresh();
    }

    void Close()
    {
        IsOpen = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
        if (OnClosed != null) OnClosed();
    }

    void Done()
    {
        if (held != null || pendingNew != null) return;
        Close();
    }

    void Rotate()
    {
        if (held == null) return;
        heldRotated = !heldRotated;
        Refresh();
    }

    void Cancel()
    {
        if (held == null || origin == null) return;
        Grid.Place(origin.def, origin.rotated, origin.x, origin.y);
        origin = null;
        if (pendingNew != null)
        {
            held = pendingNew;
            heldRotated = false;
            pendingNew = null;
        }
        else held = null;
        VaultManager.Instance.Recalculate();
        Refresh();
    }

    void PickUp(PlacedRelic p)
    {
        if (held != null && origin == null) pendingNew = held;
        Grid.Remove(p);
        held = p.def;
        heldRotated = p.rotated;
        origin = p;
        VaultManager.Instance.Recalculate();
        Refresh();
    }

    void OnCellTapped(int cx, int cy)
    {
        var at = Grid.At(cx, cy);

        if (held != null)
        {
            if (at != null)
            {
                if (origin == null)
                {
                    PickUp(at);
                }
                else
                {
                    notice = "Place the skill you are holding first.";
                    Refresh();
                }
                return;
            }
            TryPlaceHeld(cx, cy);
            return;
        }

        if (at != null) PickUp(at);
    }

    void TryPlaceHeld(int cx, int cy)
    {
        int ax;
        int ay;
        if (!FindCovering(cx, cy, out ax, out ay))
        {
            notice = "It does not fit there. Pick a green cell or rotate.";
            Refresh();
            return;
        }

        Grid.Place(held, heldRotated, ax, ay);
        SoundManager.Play(Sfx.Place);

        if (origin != null && pendingNew != null)
        {
            held = pendingNew;
            heldRotated = false;
            pendingNew = null;
        }
        else held = null;
        origin = null;

        VaultManager.Instance.Recalculate();
        Refresh();
    }

    bool FindCovering(int cx, int cy, out int ax, out int ay)
    {
        int w = heldRotated ? held.height : held.width;
        int h = heldRotated ? held.width : held.height;
        for (int dy = 0; dy < h; dy++)
        {
            for (int dx = 0; dx < w; dx++)
            {
                int x = cx - dx;
                int y = cy - dy;
                if (Grid.CanPlace(held, heldRotated, x, y))
                {
                    ax = x;
                    ay = y;
                    return true;
                }
            }
        }
        ax = 0;
        ay = 0;
        return false;
    }

    Vector2 CellPos(int cx, int cy)
    {
        float px = (cx - (Grid.Width - 1) * 0.5f) * Step;
        float py = ((Grid.Height - 1) * 0.5f - cy) * Step;
        return new Vector2(px, py);
    }

    void Refresh()
    {
        foreach (var o in spawned)
            if (o != null) Destroy(o);
        spawned.Clear();

        var grid = Grid;
        bool anyValid = false;

        for (int cy = 0; cy < grid.Height; cy++)
        {
            for (int cx = 0; cx < grid.Width; cx++)
            {
                int x = cx;
                int y = cy;
                Color col = new Color(0.12f, 0.19f, 0.32f, 1f);
                if (held != null && grid.At(cx, cy) == null)
                {
                    int ax;
                    int ay;
                    if (FindCovering(cx, cy, out ax, out ay))
                    {
                        col = new Color(0.22f, 0.62f, 0.36f, 1f);
                        anyValid = true;
                    }
                }
                var cell = MakeImage("Cell", gridRoot, CellPos(cx, cy), new Vector2(cellSize, cellSize), col);
                var btn = cell.gameObject.AddComponent<Button>();
                btn.targetGraphic = cell;
                btn.onClick.AddListener(() => OnCellTapped(x, y));
                spawned.Add(cell.gameObject);
            }
        }

        foreach (var p in grid.Placed)
        {
            Vector2 a = CellPos(p.x, p.y);
            Vector2 b = CellPos(p.x + p.Width - 1, p.y + p.Height - 1);
            Vector2 size = new Vector2(p.Width * cellSize + (p.Width - 1) * spacing,
                                       p.Height * cellSize + (p.Height - 1) * spacing);
            var img = MakeImage("Relic", gridRoot, (a + b) * 0.5f, size, p.def.color);
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            PlacedRelic captured = p;
            btn.onClick.AddListener(() => OnCellTapped(captured.x, captured.y));
            MakeLabel(img.rectTransform, p.def.name, size);
            spawned.Add(img.gameObject);
        }

        if (held != null && !anyValid && string.IsNullOrEmpty(notice))
            notice = "No green cells. Rotate it, or tap another skill to move it.";

        string info;
        if (held != null)
            info = (origin == null ? "Place: " : "Moving: ") + held.name + (heldRotated ? " (rotated)" : "")
                   + "\nTap a green cell. Use Rotate to turn it.";
        else
            info = "Tap a skill to pick it up and move it.";
        if (pendingNew != null) info += "\nWaiting to be placed: " + pendingNew.name;
        if (!string.IsNullOrEmpty(notice))
        {
            info += "\n" + notice;
            notice = "";
        }
        infoText.text = info;

        readoutText.text = VaultCalc.Describe(VaultManager.Instance.Summary);
        rotateButton.interactable = held != null;
        cancelButton.interactable = held != null && origin != null;
        doneButton.interactable = held == null && pendingNew == null;
    }

    Image MakeImage(string objName, RectTransform parent, Vector2 pos, Vector2 size, Color color)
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
        img.sprite = cellSprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        return img;
    }

    void MakeLabel(RectTransform parent, string text, Vector2 size)
    {
        var go = new GameObject("Label", typeof(RectTransform));
        var rt = (RectTransform)go.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = 30;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = new Color(0.08f, 0.12f, 0.2f);
        t.raycastTarget = false;
    }
}