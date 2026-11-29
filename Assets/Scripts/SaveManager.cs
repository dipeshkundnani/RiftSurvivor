using UnityEngine;

[System.Serializable]
public class SaveData
{
    public int shards;
    public int vitality;
    public int velocity;
    public int magnet;
    public int might;
    public int grid;
    public int hero;
    public int bestSeconds;
    public int runs;
    public int victories;
    public bool tutorialDone;
}

public static class SaveManager
{
    const string Key = "save_v1";
    static SaveData data;

    public static SaveData Data
    {
        get
        {
            if (data == null)
            {
                string json = PlayerPrefs.GetString(Key, "");
                data = string.IsNullOrEmpty(json) ? new SaveData() : JsonUtility.FromJson<SaveData>(json);
                if (data == null) data = new SaveData();
            }
            return data;
        }
    }

    public static void Save()
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        data = new SaveData();
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}