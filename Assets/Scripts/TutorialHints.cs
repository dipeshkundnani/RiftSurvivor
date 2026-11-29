using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TutorialHints : MonoBehaviour
{
    public static TutorialHints Instance;
    public TMP_Text text;

    static readonly string[] Lines =
    {
        "Drag anywhere to move",
        "You shoot automatically. Stay near the enemies!",
        "Tap DASH to slip through danger",
        "Collect cyan XP Orbs to level up"
    };

    readonly bool[] shown = new bool[4];
    readonly Queue<string> queue = new Queue<string>();
    bool active;
    float elapsed;
    Coroutine routine;

    void Awake()
    {
        Instance = this;
        active = !SaveManager.Data.tutorialDone;
        if (text != null) text.gameObject.SetActive(false);
    }

    public static void Hint(int i)
    {
        if (Instance != null) Instance.Trigger(i);
    }

    void Update()
    {
        if (!active) return;
        elapsed += Time.deltaTime;
        if (elapsed > 1f) Trigger(0);
        if (elapsed > 8f) Trigger(1);
        if (elapsed > 20f) Trigger(2);
    }

    void Trigger(int i)
    {
        if (!active || shown[i]) return;
        shown[i] = true;
        queue.Enqueue(Lines[i]);
        if (routine == null) routine = StartCoroutine(Run());
    }

    IEnumerator Run()
    {
        while (queue.Count > 0)
        {
            text.text = queue.Dequeue();
            text.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(3.5f);
            text.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.4f);
        }
        routine = null;
    }
}