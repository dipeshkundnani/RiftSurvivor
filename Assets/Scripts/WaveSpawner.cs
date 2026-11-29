using TMPro;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject crawlerPrefab;
    public GameObject spitterPrefab;
    public GameObject brutePrefab;
    public GameObject wardenPrefab;
    public GameObject titanPrefab;
    public Transform player;
    public TMP_Text timerText;
    public TMP_Text waveText;

    public float spawnRadius = 16f;
    public float arenaHalf = 24f;
    public float minSpawnDistance = 12f;
    public float startInterval = 1.5f;
    public float minInterval = 0.3f;
    public float rampSeconds = 300f;
    public int maxAlive = 150;
    public float healthPerMinute = 0.25f;
    public float speedPerMinute = 0.1f;
    public float maxCrawlerSpeed = 5.5f;
    public float bruteInterval = 12f;
    public int maxBrutes = 6;
    public float bossIntervalMult = 3f;
    public int bossMaxAlive = 25;

    public float[] waveStarts = { 0f, 45f, 95f, 155f, 215f };

    static readonly string[] waveNames = { "WAVE 1", "WAVE 2", "WARDEN COMING!", "SWARM", "BOSS" };
    static readonly float[] intervalMult = { 1f, 1f, 1f, 0.5f, 1.6f };
    static readonly float[] spitterChance = { 0f, 0.2f, 0.2f, 0.1f, 0f };
    static readonly int[] extraSpawns = { 0, 0, 0, 2, 0 };
    static readonly bool[] bruteWave = { false, false, true, true, false };

    public int Wave { get; private set; } = -1;
    public float Elapsed { get { return elapsed; } }

    float elapsed;
    float spawnTimer;
    float bruteTimer;
    int currentLimit;

    void Awake()
    {
        if (player == null)
        {
            var ph = FindFirstObjectByType<PlayerHealth>();
            if (ph != null) player = ph.transform;
        }
        if (timerText == null)
        {
            var go = GameObject.Find("TimerText");
            if (go != null) timerText = go.GetComponent<TMP_Text>();
        }
        if (waveText == null)
        {
            var go = GameObject.Find("WaveText");
            if (go != null) waveText = go.GetComponent<TMP_Text>();
        }
    }

    int CurrentWave()
    {
        int w = 0;
        for (int i = 0; i < waveStarts.Length && i < waveNames.Length; i++)
            if (elapsed >= waveStarts[i]) w = i;
        return w;
    }

    bool BossAlive()
    {
        foreach (var e in EnemyHealth.All)
            if (e != null && e.priorityTarget) return true;
        return false;
    }

    void EnterWave(int w)
    {
        Wave = w;
        if (WaveBanner.Instance != null) WaveBanner.Instance.Show(waveNames[w]);
        if (waveText != null) waveText.text = "WAVE " + (w + 1) + " / 5";
        if (w == 2)
        {
            bruteTimer = 4f;
            if (wardenPrefab != null) SpawnOne(wardenPrefab, elapsed / 60f, true, 1.8f);
        }
        if (w == 4 && titanPrefab != null) SpawnOne(titanPrefab, elapsed / 60f, true, 3f);

    }

    void Update()
    {
        var ph = PlayerHealth.Instance;
        if (ph == null || ph.IsDead) return;

        elapsed += Time.deltaTime;
        if (timerText != null)
        {
            int s = (int)elapsed;
            timerText.text = (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
        }

        int w = CurrentWave();
        if (w != Wave) EnterWave(w);

        bool boss = BossAlive();
        currentLimit = boss ? bossMaxAlive : maxAlive;
        float minutes = elapsed / 60f;

        if (brutePrefab != null && bruteWave[Wave] && !boss)
        {
            bruteTimer -= Time.deltaTime;
            if (bruteTimer <= 0f)
            {
                bruteTimer = bruteInterval;
                if (BruteAI.Alive < maxBrutes) SpawnOne(brutePrefab, minutes, false);
            }
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;

        float t = Mathf.Clamp01(elapsed / rampSeconds);
        spawnTimer = Mathf.Lerp(startInterval, minInterval, t) * intervalMult[Wave] * (boss ? bossIntervalMult : 1f);

        int count = boss ? 1 : 1 + (int)minutes + extraSpawns[Wave];
        for (int i = 0; i < count; i++)
        {
            GameObject prefab = crawlerPrefab;
            if (!boss && spitterPrefab != null && Random.value < spitterChance[Wave]) prefab = spitterPrefab;
            SpawnOne(prefab, minutes, false);
        }
    }

    void SpawnOne(GameObject prefab, float minutes, bool isBoss, float height = 1f)
    {
        if (!isBoss && EnemyHealth.All.Count >= currentLimit) return;

        for (int tries = 0; tries < 8; tries++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            Vector3 p = player.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * spawnRadius;
            p.x = Mathf.Clamp(p.x, -arenaHalf, arenaHalf);
            p.z = Mathf.Clamp(p.z, -arenaHalf, arenaHalf);
            p.y = isBoss ? height : 1f;

            Vector3 flat = p - player.position;
            flat.y = 0f;
            if (flat.magnitude < minSpawnDistance) continue;

            var go = Instantiate(prefab, p, Quaternion.identity);
            if (isBoss) return;

            var hp = go.GetComponent<EnemyHealth>();
            if (hp != null) hp.SetMaxHealth(hp.maxHealth * (1f + healthPerMinute * minutes));

            var chase = go.GetComponent<EnemyChase>();
            if (chase != null)
                chase.speed = Mathf.Min(chase.speed * (1f + speedPerMinute * minutes), maxCrawlerSpeed);
            return;
        }
    }
}