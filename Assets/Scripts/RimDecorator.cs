using UnityEngine;

public class RimDecorator : MonoBehaviour
{
    public GameObject[] crystals;
    public GameObject[] grounded;
    public GameObject[] inner;
    public int crystalsPerSide = 8;
    public int groundedPerSide = 14;
    public int innerCount = 40;
    public float half = 25f;
    public float keepClear = 6f;

    [Header("Camera side (south) fix")]
    public float southExtraPush = 5f;
    public float southScale = 0.7f;

    [Header("Flowers")]
    public float flowerScale = 0.6f;

    static readonly Color[] flowerTints =
    {
        new Color(0.85f, 0.78f, 0.62f),
        new Color(0.72f, 0.55f, 0.52f),
        new Color(0.78f, 0.70f, 0.50f)
    };

    void Start()
    {
        for (int side = 0; side < 4; side++)
        {
            for (int i = 0; i < crystalsPerSide; i++) Place(crystals, side, true);
            for (int i = 0; i < groundedPerSide; i++) Place(grounded, side, false);
        }
        for (int i = 0; i < innerCount; i++) PlaceInner();
    }

    Vector3 EdgePoint(int side, float push)
    {
        float t = Random.Range(-half, half);
        switch (side)
        {
            case 0: return new Vector3(t, 0f, push);
            case 1: return new Vector3(t, 0f, -push);
            case 2: return new Vector3(push, 0f, t);
            default: return new Vector3(-push, 0f, t);
        }
    }

    void Place(GameObject[] list, int side, bool lift)
    {
        if (list == null || list.Length == 0) return;
        var prefab = list[Random.Range(0, list.Length)];

        bool south = side == 1;
        float push = half + Random.Range(0.8f, 3.5f) + (south ? southExtraPush : 0f);
        Vector3 p = EdgePoint(side, push);

        float tilt = lift ? Random.Range(-15f, 15f) : 0f;
        var c = Instantiate(prefab, p, Quaternion.Euler(0f, Random.Range(0f, 360f), tilt), transform);
        c.transform.localScale *= Random.Range(0.8f, 1.5f) * (south ? southScale : 1f);
        if (lift) c.transform.position += Vector3.up * c.transform.localScale.y * 0.9f;
    }

    void PlaceInner()
    {
        if (inner == null || inner.Length == 0) return;
        for (int tries = 0; tries < 10; tries++)
        {
            Vector3 p = new Vector3(Random.Range(-half + 1f, half - 1f), 0f, Random.Range(-half + 1f, half - 1f));
            if (p.magnitude < keepClear) continue;
            var prefab = inner[Random.Range(0, inner.Length)];
            var c = Instantiate(prefab, p, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform);
            c.transform.localScale *= Random.Range(0.7f, 1.3f);

            if (prefab.name.Contains("Flower"))
            {
                c.transform.localScale *= flowerScale;
                TintMuted(c);
            }
            return;
        }
    }

    void TintMuted(GameObject go)
    {
        Color color = flowerTints[Random.Range(0, flowerTints.Length)];
        var block = new MaterialPropertyBlock();
        foreach (var r in go.GetComponentsInChildren<Renderer>())
        {
            r.GetPropertyBlock(block);
            block.SetColor("_BaseColor", color);
            r.SetPropertyBlock(block);
        }
    }
}