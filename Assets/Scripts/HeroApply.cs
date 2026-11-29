using UnityEngine;

public class HeroApply : MonoBehaviour
{
    public GameObject kaelModel;   // male model (child of Player)
    public GameObject lyraModel;   // female model (child of Player)

    static readonly Color[] body = { new Color32(31, 181, 168, 255), new Color32(200, 70, 120, 255) };
    static readonly Color[] hair = { new Color32(58, 42, 92, 255), new Color32(230, 150, 60, 255) };

    void Start()
    {
        int h = Mathf.Clamp(SaveManager.Data.hero, 0, 1);

        if (kaelModel != null && lyraModel != null)
        {
            kaelModel.SetActive(h == 0);
            lyraModel.SetActive(h == 1);
            return;
        }
        foreach (var r in GetComponentsInChildren<Renderer>())
        {
            if (r.name == "Body") r.material.SetColor("_BaseColor", body[h]);
            else if (r.name == "Hair") r.material.SetColor("_BaseColor", hair[h]);
        }
    }
}