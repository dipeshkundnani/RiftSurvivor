using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class GameUIBuilder
{
    const string Dir = "Assets/GameUI";
    static readonly Color Gold = new Color32(255, 194, 74, 255);
    static readonly Color Cyan = new Color32(25, 230, 255, 255);

    [MenuItem("Tools/Game UI/1 Generate Sprites")]
    static void GenerateSprites()
    {
        Directory.CreateDirectory(Dir);
        Rounded("UI_Panel", 128, 36, 4, new Color32(36, 58, 104, 255), new Color32(20, 32, 58, 255), Gold, 0.08f, 40);
        Rounded("UI_Button", 128, 44, 4, new Color32(70, 104, 176, 255), new Color32(30, 47, 82, 255), Cyan, 0.18f, 48);
        Rounded("UI_ButtonGold", 128, 44, 4, new Color32(255, 214, 110, 255), new Color32(229, 150, 26, 255), new Color32(120, 70, 0, 255), 0.35f, 48);
        Rounded("UI_BarFrame", 128, 56, 4, new Color32(22, 34, 60, 255), new Color32(10, 16, 30, 255), new Color32(120, 150, 200, 255), 0.05f, 60);
        Rounded("UI_Cell", 128, 24, 0, Color.white, new Color(0.85f, 0.85f, 0.85f, 1f), Color.white, 0.10f, 28);
        Rounded("UI_RoundButton", 256, 128, 8, new Color32(46, 70, 120, 255), new Color32(20, 32, 58, 255), Gold, 0.20f, 0);
        Gloss("UI_Gloss");
        AssetDatabase.Refresh();
        Debug.Log("Game UI sprites created in " + Dir);
    }

    static void Rounded(string name, int size, int radius, int border, Color top, Color bottom, Color borderCol, float gloss, int slice)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float half = size * 0.5f;
        float b = half - radius;
        for (int y = 0; y < size; y++)
        {
            float t = (y + 0.5f) / size;
            Color fill = Color.Lerp(bottom, top, t);
            if (t > 0.5f) fill = Color.Lerp(fill, Color.white, gloss * Mathf.InverseLerp(0.5f, 1f, t));
            for (int x = 0; x < size; x++)
            {
                float px = Mathf.Abs(x + 0.5f - half) - b;
                float py = Mathf.Abs(y + 0.5f - half) - b;
                float d = new Vector2(Mathf.Max(px, 0f), Mathf.Max(py, 0f)).magnitude + Mathf.Min(Mathf.Max(px, py), 0f) - radius;
                float outer = Mathf.Clamp01(0.5f - d);
                float inner = border > 0 ? Mathf.Clamp01(0.5f - (d + border)) : 1f;
                Color c = Color.Lerp(borderCol, fill, inner);
                c.a = outer;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        string path = Dir + "/" + name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        ConfigureSprite(path, slice);
    }

    static void Gloss(string name)
    {
        int w = 8;
        int h = 64;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
        {
            float t = (y + 0.5f) / h;
            float v = Mathf.Lerp(0.72f, 1f, t);
            if (t > 0.55f) v = Mathf.Lerp(v, 1f, 0.5f);
            for (int x = 0; x < w; x++) tex.SetPixel(x, y, new Color(v, v, v, 1f));
        }
        tex.Apply();
        string path = Dir + "/" + name + ".png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        ConfigureSprite(path, 0);
    }

    static void ConfigureSprite(string path, int slice)
    {
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.spriteBorder = new Vector4(slice, slice, slice, slice);
        ti.alphaIsTransparency = true;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Bilinear;
        ti.wrapMode = TextureWrapMode.Clamp;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.SaveAndReimport();
    }

    static Sprite Load(string n)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(Dir + "/" + n + ".png");
    }

    [MenuItem("Tools/Game UI/2 Apply Style To Canvas")]
    static void Apply()
    {
        Sprite panel = Load("UI_Panel");
        Sprite button = Load("UI_Button");
        Sprite gold = Load("UI_ButtonGold");
        Sprite barFrame = Load("UI_BarFrame");
        Sprite round = Load("UI_RoundButton");
        Sprite gloss = Load("UI_Gloss");
        if (panel == null || button == null || gold == null || barFrame == null || round == null || gloss == null)
        {
            EditorUtility.DisplayDialog("Game UI", "Run '1 Generate Sprites' first.", "OK");
            return;
        }

        TMP_FontAsset font = null;
        if (Directory.Exists("Assets/Fonts"))
        {
            var guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/Fonts" });
            if (guids.Length > 0)
                font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }
        if (font != null) StyleFontMaterial(font);
        Material outlineMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");

        int styled = 0;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (EditorUtility.IsPersistent(t)) continue;
            if (t.GetComponentInParent<Canvas>(true) == null) continue;

            switch (t.name)
            {
                case "VaultButton":
                case "KaelButton":
                case "LyraButton":                
                case "SanctuaryButton":
                case "SanctuaryBackButton":
                case "CloseButton":
                case "SettingsButton":
                case "PrivacyButton":
                case "SettingCloseButton":
                case "VibrationToggle":
                case "PauseButton":
                case "PauseSettingsButton":
                case "PauseRestartButton":
                case "HomeButton":
                case "RotateButton":
                case "CancelButton":
                    StyleButton(t, button); styled++; break;
                case "PlayButton":
                case "ResumeButton":
                case "DoneButton":
                case "PlayAgainButton":
                case "RestartButton":
                    StyleButton(t, gold); styled++; break;
                case "DashButton":
                    StyleRound(t, round); styled++; break;
                case "HealthBar":
                case "XPBar":
                case "BossBar":
                    StyleBar(t, barFrame, gloss); styled++; break;
                case "Card1":
                case "Card2":
                case "Card3":
                    StyleButton(t, panel); styled++; break;
                case "GridFrame":
                    SetSprite(t.GetComponent<Image>(), panel, Color.white); styled++; break;
                case "Header":
                case "Title":
                case "Stats":
                case "Subtitle":
                    AddIfMissing<UIPopIn>(t.gameObject); break;
            }
        }

        foreach (var txt in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (EditorUtility.IsPersistent(txt)) continue;
            if (txt.GetComponentInParent<Canvas>(true) == null) continue;
            if (font != null)
            {
                txt.font = font;
                txt.fontSharedMaterial = font.material;
            }
            else if (outlineMat != null)
            {
                txt.fontSharedMaterial = outlineMat;
            }
            EditorUtility.SetDirty(txt);
        }

        foreach (var b in Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (EditorUtility.IsPersistent(b)) continue;
            if (b.GetComponentInParent<Canvas>(true) == null) continue;
            AddIfMissing<UIPress>(b.gameObject);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Game UI style applied to " + styled + " objects. Press Ctrl+S.");
    }

    static void SetSprite(Image img, Sprite s, Color c)
    {
        if (img == null) return;
        img.sprite = s;
        img.type = Image.Type.Sliced;
        img.color = c;
        EditorUtility.SetDirty(img);
    }

    static void FixButtonColors(Button btn)
    {
        if (btn == null) return;
        var cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = Color.white;
        cb.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        cb.selectedColor = Color.white;
        cb.fadeDuration = 0.05f;
        btn.colors = cb;
        EditorUtility.SetDirty(btn);
    }

    static void StyleButton(Transform t, Sprite s)
    {
        SetSprite(t.GetComponent<Image>(), s, Color.white);
        FixButtonColors(t.GetComponent<Button>());
        var label = t.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.fontStyle = FontStyles.Bold;
            if (t.name.StartsWith("Card") == false) label.color = new Color32(244, 248, 255, 255);
            EditorUtility.SetDirty(label);
        }
    }

    static void StyleRound(Transform t, Sprite s)
    {
        var img = t.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = s;
            img.type = Image.Type.Simple;
            img.preserveAspect = true;
            img.color = Color.white;
            EditorUtility.SetDirty(img);
        }
        FixButtonColors(t.GetComponent<Button>());
        var fill = t.Find("Fill") as RectTransform;
        if (fill != null)
        {
            fill.offsetMin = new Vector2(16f, 16f);
            fill.offsetMax = new Vector2(-16f, -16f);
            EditorUtility.SetDirty(fill);
        }
    }

    static void StyleBar(Transform t, Sprite frame, Sprite gloss)
    {
        SetSprite(t.GetComponent<Image>(), frame, Color.white);
        var fill = t.Find("Fill");
        if (fill == null) return;
        var fi = fill.GetComponent<Image>();
        if (fi == null) return;
        fi.sprite = gloss;
        fi.type = Image.Type.Simple;
        EditorUtility.SetDirty(fi);
    }

    static void StyleFontMaterial(TMP_FontAsset font)
    {
        var mat = font.material;
        if (mat == null) return;
        mat.EnableKeyword(ShaderUtilities.Keyword_Outline);
        mat.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.04f, 0.07f, 0.14f, 1f));
        mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.22f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
    }

    static void AddIfMissing<T>(GameObject go) where T : Component
    {
        if (go.GetComponent<T>() == null) Undo.AddComponent<T>(go);
    }
}