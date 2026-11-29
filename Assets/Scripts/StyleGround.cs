using UnityEngine;

public class StyleGround : MonoBehaviour
{
    public Color grassA = new Color(0.36f, 0.62f, 0.27f);
    public Color grassB = new Color(0.29f, 0.54f, 0.23f);
    public float tiles = 3f;

    void Start()
    {
        int size = 256;
        int cell = 16;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        int cells = size / cell;
        Color[] cellColors = new Color[cells * cells];
        for (int i = 0; i < cellColors.Length; i++)
            cellColors[i] = Color.Lerp(grassA, grassB, Random.value);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, cellColors[(y / cell) * cells + (x / cell)]);

        tex.wrapMode = TextureWrapMode.Repeat;
        tex.Apply();

        var mat = GetComponent<Renderer>().material;
        mat.SetTexture("_BaseMap", tex);
        mat.SetTextureScale("_BaseMap", new Vector2(tiles, tiles));
    }
}