using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RiftDash : MonoBehaviour
{
    public float dashDistance = 5f;
    public float dashTime = 0.15f;
    public float invulnerableTime = 0.4f;
    public float cooldown = 3f;
    public Image cooldownFill;
    public TrailRenderer dashTrail;
    public ParticleSystem stardust;

    PlayerMove3D move;
    PlayerHealth health;
    CharacterController cc;
    float cooldownTimer;
    float invulnTimer;
    float dashTimer;
    Vector3 dashDir;

    void Awake()
    {
        move = GetComponent<PlayerMove3D>();
        health = GetComponent<PlayerHealth>();
        cc = GetComponent<CharacterController>();
        if (dashTrail != null) dashTrail.emitting = false;
    }

    public void TryDash()
    {
        if (cooldownTimer > 0f || dashTimer > 0f) return;
        if (health != null && health.IsDead) return;

        Vector2 inp = move.CurrentInput;
        dashDir = inp.sqrMagnitude > 0.01f ? new Vector3(inp.x, 0f, inp.y).normalized : transform.forward;
        dashDir.y = 0f;

        dashTimer = dashTime;
        SoundManager.Play(Sfx.Dash);
        invulnTimer = invulnerableTime;
        cooldownTimer = cooldown;
        move.locked = true;
        if (health != null) health.Invulnerable = true;
        if (dashTrail != null) dashTrail.emitting = true;
        if (stardust != null) stardust.Play();
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k != null && k.spaceKey.wasPressedThisFrame) TryDash();

        if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            cc.Move(dashDir * (dashDistance / dashTime) * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(dashDir);
            if (dashTimer <= 0f)
            {
                move.locked = false;
                if (dashTrail != null) dashTrail.emitting = false;
                if (stardust != null) stardust.Stop();
            }
        }

        if (invulnTimer > 0f)
        {
            invulnTimer -= Time.deltaTime;
            if (invulnTimer <= 0f && health != null) health.Invulnerable = false;
        }

        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;
        if (cooldownFill != null)
            cooldownFill.fillAmount = 1f - Mathf.Clamp01(cooldownTimer / cooldown);
    }
}