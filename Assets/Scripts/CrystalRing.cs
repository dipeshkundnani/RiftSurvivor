using UnityEngine;

public class CrystalRing : MonoBehaviour
{
    public GameObject crystalPrefab;
    public int count = 12;
    public float bodyRadius = 3f;
    public float crystalScale = 1.4f;

    void Start()
    {
        if (crystalPrefab == null) return;
        for (int i = 0; i < count; i++)
        {
            float a = i * 360f / count;
            Vector3 dir = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
            if (dir.z > 0.7f) continue;
            Vector3 normal = (dir * Mathf.Cos(35f * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(35f * Mathf.Deg2Rad)).normalized;
            var c = Instantiate(crystalPrefab, transform);
            c.transform.localPosition = normal * (bodyRadius + 0.8f);
            c.transform.localRotation = Quaternion.FromToRotation(Vector3.up, normal);
            c.transform.localScale = crystalPrefab.transform.localScale * crystalScale;
        }
    }
}