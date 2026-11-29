using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;

// Read-only helper: writes the Canvas tree of the open scene (names, inactive flags, TMP text)
// to Assets/CanvasHierarchy.txt. Safe to delete after use.
public static class ExportCanvasHierarchy
{
    [MenuItem("Tools/Export Canvas Hierarchy")]
    static void Export()
    {
        var sb = new StringBuilder();
        foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (c.transform.parent != null) continue;
            Walk(c.transform, 0, sb);
        }
        File.WriteAllText("Assets/CanvasHierarchy.txt", sb.ToString());
        AssetDatabase.Refresh();
        Debug.Log("Saved Assets/CanvasHierarchy.txt");
    }

    static void Walk(Transform t, int depth, StringBuilder sb)
    {
        sb.Append(new string(' ', depth * 2)).Append(t.name);
        if (!t.gameObject.activeSelf) sb.Append(" (inactive)");
        var tmp = t.GetComponent<TMP_Text>();
        if (tmp != null) sb.Append("  [text: ").Append(tmp.text.Replace("\n", " ")).Append("]");
        sb.AppendLine();
        foreach (Transform child in t) Walk(child, depth + 1, sb);
    }
}
