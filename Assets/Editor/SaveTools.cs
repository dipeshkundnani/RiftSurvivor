using UnityEditor;

public static class SaveTools
{
    [MenuItem("Tools/Rift Walker/Reset Save")]
    static void ResetSave() { SaveManager.Reset(); }

    [MenuItem("Tools/Rift Walker/Add 1000 Shards (test)")]
    static void AddShards()
    {
        SaveManager.Data.shards += 1000;
        SaveManager.Save();
    }
}