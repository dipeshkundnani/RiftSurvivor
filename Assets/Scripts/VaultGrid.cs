using System.Collections.Generic;
using UnityEngine;

public class PlacedRelic
{
    public RelicDef def;
    public bool rotated;
    public int x;
    public int y;
    public int Width { get { return rotated ? def.height : def.width; } }
    public int Height { get { return rotated ? def.width : def.height; } }

    public bool Occupies(int cx, int cy)
    {
        return cx >= x && cx < x + Width && cy >= y && cy < y + Height;
    }
}

public class VaultGrid
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    public readonly List<PlacedRelic> Placed = new List<PlacedRelic>();

    public VaultGrid(int w, int h)
    {
        Width = w;
        Height = h;
    }

    public void Expand(int w, int h)
    {
        Width = Mathf.Max(Width, w);
        Height = Mathf.Max(Height, h);
    }

    public PlacedRelic At(int cx, int cy)
    {
        foreach (var p in Placed)
            if (p.Occupies(cx, cy)) return p;
        return null;
    }

    public bool Has(RelicId id)
    {
        foreach (var p in Placed)
            if (p.def.id == id) return true;
        return false;
    }

    public bool CanPlace(RelicDef def, bool rotated, int x, int y, PlacedRelic ignore = null)
    {
        int w = rotated ? def.height : def.width;
        int h = rotated ? def.width : def.height;
        if (x < 0 || y < 0 || x + w > Width || y + h > Height) return false;
        for (int cx = x; cx < x + w; cx++)
        {
            for (int cy = y; cy < y + h; cy++)
            {
                var o = At(cx, cy);
                if (o != null && o != ignore) return false;
            }
        }
        return true;
    }

    public PlacedRelic Place(RelicDef def, bool rotated, int x, int y)
    {
        if (!CanPlace(def, rotated, x, y)) return null;
        var p = new PlacedRelic { def = def, rotated = rotated, x = x, y = y };
        Placed.Add(p);
        return p;
    }

    public void Remove(PlacedRelic p)
    {
        Placed.Remove(p);
    }

    public bool FindFreeSpot(RelicDef def, out bool rotated, out int x, out int y)
    {
        for (int r = 0; r < 2; r++)
        {
            if (r == 1 && def.width == def.height) break;
            bool rot = r == 1;
            for (int cy = 0; cy < Height; cy++)
            {
                for (int cx = 0; cx < Width; cx++)
                {
                    if (CanPlace(def, rot, cx, cy))
                    {
                        rotated = rot;
                        x = cx;
                        y = cy;
                        return true;
                    }
                }
            }
        }
        rotated = false;
        x = 0;
        y = 0;
        return false;
    }

    public List<PlacedRelic> Touching(PlacedRelic a)
    {
        var result = new List<PlacedRelic>();
        foreach (var b in Placed)
        {
            if (b == a) continue;
            if (AreAdjacent(a, b)) result.Add(b);
        }
        return result;
    }

    static bool AreAdjacent(PlacedRelic a, PlacedRelic b)
    {
        bool xTouch = (a.x + a.Width == b.x || b.x + b.Width == a.x)
                      && a.y < b.y + b.Height && b.y < a.y + a.Height;
        bool yTouch = (a.y + a.Height == b.y || b.y + b.Height == a.y)
                      && a.x < b.x + b.Width && b.x < a.x + a.Width;
        return xTouch || yTouch;
    }
}