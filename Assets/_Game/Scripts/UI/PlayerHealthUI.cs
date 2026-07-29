using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives the player's health bar and damage flash overlay on the HUD.
/// </summary>
public class PlayerHealthUI : MonoBehaviour
{
    [Header("Health Bar")]
    [SerializeField]
    private Image healthBarFill;

    [SerializeField]
    private TextMeshProUGUI healthText;

    [Header("Damage Flash")]
    [SerializeField]
    private Image damageFlashImage;

    [SerializeField]
    private float flashDuration = 0.3f;

    [SerializeField]
    private float flashMaxAlpha = 0.4f;

    [Header("Color Gradient")]
    [SerializeField]
    private Color healthColorFull = new Color(0.2f, 0.85f, 0.2f);

    [SerializeField]
    private Color healthColorEmpty = new Color(0.9f, 0.15f, 0.15f);

    private HealthSystem healthSystem;
    private float flashTimer;
    private bool isFlashing;
    private float previousHealth;

    private void Start()
    {
        healthSystem = FindHealthSystem();
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged += HandleHealthChanged;
            previousHealth = healthSystem.CurrentHealth;
            HandleHealthChanged(healthSystem.CurrentHealth, healthSystem.MaxHealth);
        }

        if (damageFlashImage != null)
        {
            Color c = damageFlashImage.color;
            c.a = 0f;
            damageFlashImage.color = c;
        }
    }

    private HealthSystem FindHealthSystem()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            return player.GetComponent<HealthSystem>();
        return null;
    }

    private void OnDestroy()
    {
        if (healthSystem != null)
            healthSystem.OnHealthChanged -= HandleHealthChanged;
    }

    private void Update()
    {
        UpdateFlash();
    }

    private void HandleHealthChanged(float current, float max)
    {
        if (healthBarFill != null)
        {
            float ratio = max > 0f ? current / max : 0f;
            healthBarFill.fillAmount = ratio;
            healthBarFill.color = Color.Lerp(healthColorEmpty, healthColorFull, ratio);
        }

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";

        // Solo mostrar flash de daño cuando la salud disminuye
        if (current < previousHealth)
            TriggerFlash();

        previousHealth = current;
    }

    private void TriggerFlash()
    {
        if (damageFlashImage == null)
            return;

        isFlashing = true;
        flashTimer = flashDuration;
    }

    private void UpdateFlash()
    {
        if (!isFlashing || damageFlashImage == null)
            return;

        flashTimer -= Time.deltaTime;
        float t = Mathf.Clamp01(flashTimer / flashDuration);
        float alpha = t * flashMaxAlpha;

        Color c = damageFlashImage.color;
        c.a = alpha;
        damageFlashImage.color = c;

        if (flashTimer <= 0f)
        {
            isFlashing = false;
            c.a = 0f;
            damageFlashImage.color = c;
        }
    }
}
