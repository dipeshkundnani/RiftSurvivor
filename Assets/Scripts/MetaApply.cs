using UnityEngine;

public class MetaApply : MonoBehaviour
{
    void Start()
    {
        var d = SaveManager.Data;

        var health = GetComponent<PlayerHealth>();
        if (health != null && d.vitality > 0) health.AddMaxHealth(20f * d.vitality);

        var move = GetComponent<PlayerMove3D>();
        if (move != null) move.speed *= 1f + 0.10f * d.velocity;

        var level = GetComponent<PlayerLevel>();
        if (level != null) level.magnetRange *= 1f + 0.25f * d.magnet;

        var shoot = GetComponent<AutoShoot>();
        if (shoot != null) shoot.damageMultiplier *= 1f + 0.10f * d.might;

        if (d.grid > 0 && VaultManager.Instance != null)
        {
            VaultManager.Instance.Grid.Expand(5, 5);
            VaultManager.Instance.Recalculate();
        }

        Debug.Log("Sanctuary applied: vitality " + d.vitality + ", velocity " + d.velocity
                  + ", magnet " + d.magnet + ", might " + d.might + ", grid " + d.grid);
    }
}