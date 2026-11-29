using UnityEngine;

public class VaultManager : MonoBehaviour
{
    public static VaultManager Instance;
    public VaultGrid Grid { get; private set; }
    public VaultSummary Summary { get; private set; }
    public System.Action OnChanged;

    void Awake()
    {
        Instance = this;
        Grid = new VaultGrid(4, 4);
        Grid.Place(RelicLibrary.Get(RelicId.StarlightBow), false, 0, 0);
        Recalculate();
    }

    public void Recalculate()
    {
        Summary = VaultCalc.Compute(Grid);
        if (OnChanged != null) OnChanged();
    }

    [ContextMenu("Expand to 5x5")]
    void ExpandTo5()
    {
        if (Grid == null) return;
        Grid.Expand(5, 5);
        Recalculate();
    }
}