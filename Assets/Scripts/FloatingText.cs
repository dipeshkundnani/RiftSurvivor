using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    public float rise = 2f;
    public float life = 0.6f;
    TMP_Text tmp;
    float t;
    Color start;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
        start = tmp.color;
    }

    public void Setup(string s) { tmp.text = s; }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += Vector3.up * rise * Time.deltaTime;
        if (Camera.main != null) transform.rotation = Camera.main.transform.rotation;
        tmp.color = new Color(start.r, start.g, start.b, 1f - t / life);
        if (t >= life) Destroy(gameObject);
    }
}