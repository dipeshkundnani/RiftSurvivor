using UnityEngine;

public static class GameSettings
{
    public static float Sfx { get { return PlayerPrefs.GetFloat("sfx", 0.8f); } set { PlayerPrefs.SetFloat("sfx", value); } }
    public static float Music { get { return PlayerPrefs.GetFloat("music", 0.5f); } set { PlayerPrefs.SetFloat("music", value); } }
    public static bool Vibration { get { return PlayerPrefs.GetInt("vib", 1) == 1; } set { PlayerPrefs.SetInt("vib", value ? 1 : 0); } }
    public static void Save() { PlayerPrefs.Save(); }
}