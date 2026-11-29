using System.Text;
using UnityEngine;

public class VaultTest : MonoBehaviour
{
    [ContextMenu("Run Test A")]
    void TestA()
    {
        var g = new VaultGrid(4, 4);
        g.Place(RelicLibrary.Get(RelicId.StarlightBow), false, 0, 0);
        g.Place(RelicLibrary.Get(RelicId.EchoRune), false, 3, 0);
        g.Place(RelicLibrary.Get(RelicId.SunfireCore), false, 0, 1);
        g.Place(RelicLibrary.Get(RelicId.CryoCrystal), false, 2, 1);
        g.Place(RelicLibrary.Get(RelicId.OrbitingChakram), false, 0, 3);
        Show("Test A", g);
    }

    [ContextMenu("Run Test B")]
    void TestB()
    {
        var g = new VaultGrid(4, 4);
        g.Place(RelicLibrary.Get(RelicId.SunfireCore), false, 0, 0);
        g.Place(RelicLibrary.Get(RelicId.CryoCrystal), false, 2, 0);
        g.Place(RelicLibrary.Get(RelicId.OrbitingChakram), false, 1, 2);
        Show("Test B", g);
    }

    [ContextMenu("Run Test C (placement rules)")]
    void TestC()
    {
        var g = new VaultGrid(4, 4);
        var bow = RelicLibrary.Get(RelicId.StarlightBow);
        var sun = RelicLibrary.Get(RelicId.SunfireCore);
        var echo = RelicLibrary.Get(RelicId.EchoRune);

        Debug.Log("Bow at x=2 (out of bounds): " + g.CanPlace(bow, false, 2, 0));
        g.Place(sun, false, 0, 0);
        Debug.Log("Bow overlapping Sunfire: " + g.CanPlace(bow, false, 1, 0));
        Debug.Log("Bow rotated, x=3, y=0: " + g.CanPlace(bow, true, 3, 0));
        g.Expand(5, 5);
        Debug.Log("Bow at x=2 after expanding to 5x5: " + g.CanPlace(bow, false, 2, 0));

        bool rot;
        int fx;
        int fy;
        bool found = g.FindFreeSpot(echo, out rot, out fx, out fy);
        Debug.Log("Free spot for Echo Rune: " + found + " at x=" + fx + ", y=" + fy);
    }

    void Show(string title, VaultGrid g)
    {
        Debug.Log(title + "\n" + PrintGrid(g) + "\n" + VaultCalc.Describe(VaultCalc.Compute(g)));
    }

    static string PrintGrid(VaultGrid g)
    {
        var sb = new StringBuilder();
        for (int y = 0; y < g.Height; y++)
        {
            for (int x = 0; x < g.Width; x++)
            {
                var p = g.At(x, y);
                sb.Append(p == null ? ". " : Letter(p.def.id) + " ");
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    static string Letter(RelicId id)
    {
        switch (id)
        {
            case RelicId.StarlightBow: return "B";
            case RelicId.SunfireCore: return "S";
            case RelicId.CryoCrystal: return "C";
            case RelicId.EchoRune: return "E";
            default: return "K";
        }
    }
}