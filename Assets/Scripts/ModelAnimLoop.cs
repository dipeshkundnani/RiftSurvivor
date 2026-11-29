using UnityEngine;

public class ModelAnimLoop : MonoBehaviour
{
    Animator anim;

    void Awake() { anim = GetComponent<Animator>(); }

    void Update()
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        var s = anim.GetCurrentAnimatorStateInfo(0);
        if (s.normalizedTime >= 1f && !anim.IsInTransition(0))
            anim.Play(s.fullPathHash, 0, 0f);
    }
}