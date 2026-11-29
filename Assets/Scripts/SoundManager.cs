using System.Collections.Generic;
using UnityEngine;

public enum Sfx { Shoot, Hit, Die, Gem, LevelUp, Dash, Hurt, Click, Place, Banner, Boom, Victory, GameOver }

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioClip[] overrides;
    public AudioClip musicOverride;

    const int Rate = 44100;
    AudioSource music;
    readonly List<AudioSource> pool = new List<AudioSource>();
    readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();
    readonly Dictionary<Sfx, float> lastPlayed = new Dictionary<Sfx, float>();
    int next;

    public static void Play(Sfx s, float volume = 1f)
    {
        if (Instance != null) Instance.PlayInternal(s, volume);
    }

    public static void Refresh()
    {
        if (Instance != null) Instance.ApplyVolumes();
    }

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        for (int i = 0; i < 12; i++)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.playOnAwake = false;
            pool.Add(a);
        }
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.playOnAwake = false;

        BuildClips();
        music.clip = musicOverride != null ? musicOverride : MakeMusic();
        ApplyVolumes();
        music.Play();
    }

    void ApplyVolumes()
    {
        if (music != null) music.volume = GameSettings.Music * 0.5f;
    }

    float MinGap(Sfx s)
    {
        switch (s)
        {
            case Sfx.Shoot: return 0.05f;
            case Sfx.Hit: return 0.04f;
            case Sfx.Die: return 0.05f;
            case Sfx.Gem: return 0.04f;
            case Sfx.Click: return 0.08f;
            default: return 0f;
        }
    }

    void PlayInternal(Sfx s, float volume)
    {
        AudioClip c;
        if (!clips.TryGetValue(s, out c) || c == null) return;

        float now = Time.unscaledTime;
        float last;
        if (lastPlayed.TryGetValue(s, out last) && now - last < MinGap(s)) return;
        lastPlayed[s] = now;

        var a = pool[next];
        next = (next + 1) % pool.Count;
        a.clip = c;
        a.volume = GameSettings.Sfx * volume;
        a.pitch = (s == Sfx.Shoot || s == Sfx.Hit || s == Sfx.Gem) ? Random.Range(0.92f, 1.08f) : 1f;
        a.Play();
    }

    void BuildClips()
    {
        clips[Sfx.Shoot] = Tone("shoot", 0.09f, 900f, 300f, 0.22f, false);
        clips[Sfx.Hit] = Noise("hit", 0.06f, 0.35f, 0.5f, false);
        clips[Sfx.Die] = Noise("die", 0.16f, 0.5f, 0.25f, false);
        clips[Sfx.Gem] = Arp("gem", new[] { 1319f, 1760f }, 0.06f, 0.25f);
        clips[Sfx.LevelUp] = Arp("levelup", new[] { 523f, 659f, 784f, 1047f }, 0.09f, 0.3f);
        clips[Sfx.Dash] = Noise("dash", 0.22f, 0.4f, 0.3f, true);
        clips[Sfx.Hurt] = Tone("hurt", 0.16f, 160f, 70f, 0.5f, true);
        clips[Sfx.Click] = Tone("click", 0.04f, 1200f, 900f, 0.25f, false);
        clips[Sfx.Place] = Arp("place", new[] { 330f, 495f }, 0.07f, 0.35f);
        clips[Sfx.Banner] = Tone("banner", 0.5f, 220f, 205f, 0.25f, true);
        clips[Sfx.Boom] = Tone("boom", 0.45f, 90f, 35f, 0.8f, false);
        clips[Sfx.Victory] = Arp("victory", new[] { 523f, 659f, 784f, 1047f, 1319f }, 0.14f, 0.3f);
        clips[Sfx.GameOver] = Arp("gameover", new[] { 440f, 349f, 294f, 220f }, 0.18f, 0.3f);

        if (overrides != null)
        {
            for (int i = 0; i < overrides.Length; i++)
                if (overrides[i] != null) clips[(Sfx)i] = overrides[i];
        }
    }

    static AudioClip Clip(string n, float[] d)
    {
        var c = AudioClip.Create(n, d.Length, 1, Rate, false);
        c.SetData(d, 0);
        return c;
    }

    static AudioClip Tone(string n, float dur, float f0, float f1, float vol, bool square)
    {
        int count = (int)(dur * Rate);
        var d = new float[count];
        float phase = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count;
            phase += Mathf.Lerp(f0, f1, t) / Rate;
            float s = Mathf.Sin(phase * Mathf.PI * 2f);
            if (square) s = Mathf.Sign(s) * 0.6f;
            float env = Mathf.Pow(1f - t, 2f) * Mathf.Min(1f, i / 80f);
            d[i] = s * env * vol;
        }
        return Clip(n, d);
    }

    static AudioClip Noise(string n, float dur, float vol, float smooth, bool whoosh)
    {
        int count = (int)(dur * Rate);
        var d = new float[count];
        var rnd = new System.Random(5);
        float low = 0f;
        for (int i = 0; i < count; i++)
        {
            float t = (float)i / count;
            float w = (float)(rnd.NextDouble() * 2.0 - 1.0);
            low = Mathf.Lerp(low, w, smooth);
            float env = whoosh ? Mathf.Sin(t * Mathf.PI) : Mathf.Pow(1f - t, 2f);
            d[i] = low * env * vol;
        }
        return Clip(n, d);
    }

    static AudioClip Arp(string n, float[] freqs, float noteDur, float vol)
    {
        int per = (int)(noteDur * Rate);
        var d = new float[per * freqs.Length + (int)(0.1f * Rate)];
        for (int k = 0; k < freqs.Length; k++)
        {
            int tail = per + (int)(0.1f * Rate);
            for (int i = 0; i < tail; i++)
            {
                int idx = k * per + i;
                if (idx >= d.Length) break;
                float t = (float)i / tail;
                d[idx] += Mathf.Sin(2f * Mathf.PI * freqs[k] * i / Rate) * Mathf.Pow(1f - t, 2f) * vol;
            }
        }
        return Clip(n, d);
    }

    static AudioClip MakeMusic()
    {
        int rate = 22050;
        float bpm = 96f;
        float beat = 60f / bpm;
        int beats = 32;
        int count = (int)(beats * beat * rate);
        var d = new float[count];
        float[][] chords =
        {
            new[] { 220.00f, 261.63f, 329.63f },
            new[] { 174.61f, 220.00f, 261.63f },
            new[] { 261.63f, 329.63f, 392.00f },
            new[] { 196.00f, 246.94f, 293.66f }
        };
        float[] scale = { 440f, 523.25f, 587.33f, 659.25f, 783.99f, 880f };
        float barLen = beat * 8f;

        for (int i = 0; i < count; i++)
        {
            float time = (float)i / rate;
            int bar = Mathf.FloorToInt(time / barLen) % 4;
            float inBar = (time % barLen) / barLen;
            float pad = 0f;
            foreach (var f in chords[bar]) pad += Mathf.Sin(2f * Mathf.PI * f * time);
            d[i] = pad * Mathf.Sin(Mathf.PI * inBar) * 0.06f;
        }

        var rnd = new System.Random(11);
        int notes = beats * 2;
        for (int n = 0; n < notes - 3; n++)
        {
            float f = scale[rnd.Next(scale.Length)];
            int start = (int)(n * beat * 0.5f * rate);
            int len = (int)(beat * 0.8f * rate);
            for (int k = 0; k < len && start + k < count; k++)
            {
                float t = (float)k / len;
                d[start + k] += Mathf.Sin(2f * Mathf.PI * f * k / rate) * Mathf.Pow(1f - t, 2.5f) * 0.05f;
            }
        }

        var clip = AudioClip.Create("music", count, 1, rate, false);
        clip.SetData(d, 0);
        return clip;
    }
}