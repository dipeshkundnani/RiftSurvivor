using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    public GameObject panel;
    public Button[] cardButtons;
    public TMP_Text[] cardTitles;
    public TMP_Text[] cardDescs;
    public VaultUI vaultUI;

    class Choice
    {
        public string title;
        public string desc;
        public bool isRelic;
        public Action apply;
    }

    List<Choice> statPool;
    public bool IsOpen { get; private set; }

    void Awake()
    {
        if (panel != null) panel.SetActive(false);
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = UnityEngine.Random.Range(i, list.Count);
            T tmp = list[i];
            list[i] = list[j];
            list[j] = tmp;
        }
    }

    void BuildStatPool()
    {
        var level = PlayerLevel.Instance;
        var shoot = level.GetComponent<AutoShoot>();
        var move = level.GetComponent<PlayerMove3D>();
        var health = level.GetComponent<PlayerHealth>();

        statPool = new List<Choice>
        {
            new Choice { title = "Faster Shooting", desc = "Fire rate +15%", apply = () => shoot.fireRate *= 1.15f },
            new Choice { title = "Stronger Shots", desc = "Damage +20%", apply = () => shoot.damageMultiplier *= 1.2f },
            new Choice { title = "Longer Range", desc = "Shooting range +1", apply = () => shoot.range += 1f },
            new Choice { title = "Quick Feet", desc = "Move speed +10%", apply = () => move.speed *= 1.1f },
            new Choice { title = "Tough Skin", desc = "Max health +20 and heal 20", apply = () => health.AddMaxHealth(20f) },
            new Choice { title = "XP Magnet", desc = "XP pickup range +25%", apply = () => level.magnetRange *= 1.25f }
        };
    }

    public void Open()
    {
        SoundManager.Play(Sfx.LevelUp);
        if (statPool == null) BuildStatPool();

        var move = PlayerLevel.Instance.GetComponent<PlayerMove3D>();
        if (move != null) move.SetInput(Vector2.zero);

        var choices = new List<Choice>();
        var unplaced = new List<RelicDef>();
        foreach (var d in RelicLibrary.All)
            if (!VaultManager.Instance.Grid.Has(d.id)) unplaced.Add(d);

        if (unplaced.Count > 0 && vaultUI != null)
        {
            Shuffle(unplaced);
            int n = Mathf.Min(3, unplaced.Count);
            for (int i = 0; i < n; i++)
            {
                var def = unplaced[i];
                choices.Add(new Choice
                {
                    title = def.name + " (" + def.width + "x" + def.height + ")",
                    desc = def.blurb,
                    isRelic = true,
                    apply = () => ChooseRelic(def)
                });
            }
        }
        else
        {
            var picks = new List<Choice>(statPool);
            Shuffle(picks);
            for (int i = 0; i < 3; i++) choices.Add(picks[i]);
        }

        for (int i = 0; i < cardButtons.Length; i++)
        {
            bool has = i < choices.Count;
            cardButtons[i].gameObject.SetActive(has);
            if (!has) continue;
            var c = choices[i];
            cardTitles[i].text = c.title;
            cardDescs[i].text = c.desc;
            cardButtons[i].onClick.RemoveAllListeners();
            cardButtons[i].onClick.AddListener(() => Choose(c));
        }

        panel.SetActive(true);
        IsOpen = true;
        Time.timeScale = 0f;
    }

    void Choose(Choice c)
    {
        c.apply();
        if (c.isRelic) return;
        panel.SetActive(false);
        IsOpen = false;
        Time.timeScale = 1f;
        PlayerLevel.Instance.OnCardChosen();
    }

    void ChooseRelic(RelicDef def)
    {
        panel.SetActive(false);
        vaultUI.OnClosed = AfterVault;
        vaultUI.OpenWithRelic(def);
    }

    void AfterVault()
    {
        vaultUI.OnClosed = null;
        IsOpen = false;
        PlayerLevel.Instance.OnCardChosen();
    }
}