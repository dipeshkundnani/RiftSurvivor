using UnityEngine;

public class XPGem : MonoBehaviour
{
    public int value = 1;
    float speed = 6f;
    bool attracted;

    void Update()
    {
        transform.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);

        var pl = PlayerLevel.Instance;
        if (pl == null || PlayerHealth.Instance == null || PlayerHealth.Instance.IsDead) return;

        Vector3 to = pl.transform.position - transform.position;
        to.y = 0f;
        float d = to.magnitude;

        if (!attracted && d < pl.magnetRange) attracted = true;

        if (attracted)
        {
            speed += 25f * Time.deltaTime;
            transform.position += to.normalized * speed * Time.deltaTime;
            if (d < 0.7f)
            {
                pl.AddXP(value);
                SoundManager.Play(Sfx.Gem, 0.6f);
                TutorialHints.Hint(3);
                Destroy(gameObject);
            }
        }
    }
}