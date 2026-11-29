using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance;
    public float maxHealth = 100f;
    public Image healthFill;
    public Image hurtFlash;
    public GameObject gameOverPanel;
    float health;
    public bool IsDead { get; private set; }
    public bool Invulnerable;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        health = maxHealth;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateBar();
    }

    void Update()
    {
        if (hurtFlash == null) return;
        Color c = hurtFlash.color;
        c.a = Mathf.MoveTowards(c.a, 0f, 1.5f * Time.unscaledDeltaTime);
        hurtFlash.color = c;
    }

    public void TakeDamage(float dmg)
    {
        if (IsDead || Invulnerable) return;
        if (VaultManager.Instance != null && VaultManager.Instance.Summary != null)
        dmg *= 1f - VaultManager.Instance.Summary.armorBonus;
        health = Mathf.Max(0f, health - dmg);
        SoundManager.Play(Sfx.Hurt);
        UpdateBar();

        if (hurtFlash != null) hurtFlash.color = new Color(1f, 0.1f, 0.1f, 0.35f);
        if (CameraFollow3D.Instance != null) CameraFollow3D.Instance.Shake(0.15f, 0.25f);

        if (health <= 0f) Die();
    }

        void UpdateBar()
    {
        if (healthFill != null)
            healthFill.rectTransform.anchorMax = new Vector2(health / maxHealth, 1f);
    }

    public void AddMaxHealth(float amount)
    {
        maxHealth += amount;
        health += amount;
        UpdateBar();
    }

    public void Win()
    {
        IsDead = true;
        SoundManager.Play(Sfx.Victory); if (GameSettings.Vibration) Handheld.Vibrate();
        if (RunRewards.Instance != null) RunRewards.Instance.Finish(true);
        Time.timeScale = 0f;
    }
    void Die()
    {
        IsDead = true;
        SoundManager.Play(Sfx.GameOver); if (GameSettings.Vibration) Handheld.Vibrate();
        if (RunRewards.Instance != null) RunRewards.Instance.Finish(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}