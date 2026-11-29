using TMPro;
using UnityEngine;

public class RunRewards : MonoBehaviour
{
    public static RunRewards Instance;
    public TMP_Text gameOverText;
    public TMP_Text victoryText;
    bool done;

    void Awake()
    {
        Instance = this;
        RunStats.Reset();
    }

    public void Finish(bool victory)
    {
        if (done) return;
        done = true;

        var spawner = FindFirstObjectByType<WaveSpawner>();
        int waveReached = spawner != null ? Mathf.Max(1, spawner.Wave + 1) : 1;
        int seconds = spawner != null ? (int)spawner.Elapsed : 0;

        int earned = RunStats.Kills / 5 + waveReached * 10 + (victory ? 100 : 0);

        var d = SaveManager.Data;
        d.shards += earned;
        d.runs += 1;
        d.tutorialDone = true;
        if (victory) d.victories += 1;
        if (seconds > d.bestSeconds) d.bestSeconds = seconds;
        SaveManager.Save();

        string text = "Kills  " + RunStats.Kills
                    + "\nWave  " + waveReached + " / 5"
                    + "\nGems earned  +" + earned
                    + "\nTotal  " + d.shards;

        var target = victory ? victoryText : gameOverText;
        if (target != null) target.text = text;
    }
}