using System.Collections;
using TMPro;
using UnityEngine;

public class WaveBanner : MonoBehaviour
{
    public static WaveBanner Instance;
    public TMP_Text text;
    public CanvasGroup group;
    RectTransform rt;

    void Awake()
    {
        Instance = this;
        rt = text.rectTransform;
        group.alpha = 0f;
    }

    public void Show(string message)
    {
        SoundManager.Play(Sfx.Banner, 0.8f);
        StopAllCoroutines();
        StartCoroutine(Play(message));
    }

        IEnumerator Play(string message)
    {
        yield return new WaitForSecondsRealtime(0.4f);
        text.text = message;
        float t = 0f;
        float total = 2.2f;
        while (t < total)
        {   
            t += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float slide = Mathf.Clamp01(t / 0.35f);
            float ease = 1f - Mathf.Pow(1f - slide, 3f);
            rt.anchoredPosition = new Vector2(Mathf.Lerp(-600f, 0f, ease), rt.anchoredPosition.y);
            float fadeOut = t > total - 0.5f ? (total - t) / 0.5f : 1f;
            group.alpha = Mathf.Clamp01(Mathf.Min(slide * 2f, fadeOut));
            yield return null;
        }
        group.alpha = 0f;
    }
}