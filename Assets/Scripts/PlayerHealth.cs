using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("UI References")]
    public Image healthBarFill;
    public Image damageOverlay;
    public GameManager gameManager;

    private float overlayFlashTimer = 0f;
    private const float overlayFlashDuration = 0.3f;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        if (damageOverlay != null)
        {
            Color c = damageOverlay.color;
            c.a = 0f;
            damageOverlay.color = c;
        }
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    void Update()
    {
        if (overlayFlashTimer > 0f)
        {
            overlayFlashTimer -= Time.deltaTime;
            if (overlayFlashTimer <= 0f && damageOverlay != null)
            {
                Color c = damageOverlay.color;
                c.a = 0f;
                damageOverlay.color = c;
            }
        }
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();

        if (damageOverlay != null)
        {
            Color c = damageOverlay.color;
            c.a = 0.5f;
            damageOverlay.color = c;
            overlayFlashTimer = overlayFlashDuration;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        if (gameManager != null)
        {
            gameManager.ShowGameOver();
        }
    }
}