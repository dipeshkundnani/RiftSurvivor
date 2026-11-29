using UnityEngine;

public class GlowGround : MonoBehaviour
{
    public Color baseColor = new Color(0.07f, 0.04f, 0.18f);
    public Color lineColor = new Color(0.1f, 0.9f, 1f);
    public float tiles = 25f;
    public float emissionStrength = 1.5f;

    void Start()
    {
        int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var emi = new Texture2D(size, size, TextureFormat.RGBA32, true);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool line = x < 3 || y < 3;
                tex.SetPixel(x, y, line ? lineColor : baseColor);
                emi.SetPixel(x, y, line ? lineColor : Color.black);
            }
        }
        tex.wrapMode = TextureWrapMode.Repeat;
        emi.wrapMode = TextureWrapMode.Repeat;
        tex.Apply();
        emi.Apply();

        var mat = GetComponent<Renderer>().material;
        mat.SetTexture("_BaseMap", tex);
        mat.SetTextureScale("_BaseMap", new Vector2(tiles, tiles));
        mat.SetTexture("_EmissionMap", emi);
        mat.SetTextureScale("_EmissionMap", new Vector2(tiles, tiles));
        mat.SetColor("_EmissionColor", Color.white * emissionStrength);
    }
}