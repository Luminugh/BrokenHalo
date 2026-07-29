using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Drives the world-space health bar above an enemy.
/// Hides when health is full. Shows numeric text.
/// </summary>
public class EnemyHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    [Tooltip("Image whose fillAmount represents health.")]
    private Image healthBarFill;

    [SerializeField]
    [Tooltip("The Canvas group to fade in/out.")]
    private CanvasGroup canvasGroup;

    [SerializeField]
    [Tooltip("Text showing numeric health.")]
    private TextMeshProUGUI healthText;

    [Header("Settings")]
    [SerializeField]
    [Tooltip("Hide the bar when health is at or above this ratio.")]
    private float hideThreshold = 0.99f;

    [SerializeField]
    [Tooltip("Speed at which the bar fades.")]
    private float fadeSpeed = 5f;

    private HealthSystem healthSystem;
    private float targetAlpha;

    private void Awake()
    {
        healthSystem = GetComponentInParent<HealthSystem>();

        if (healthSystem == null)
            healthSystem = GetComponent<HealthSystem>();
    }

    private void Start()
    {
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged += HandleHealthChanged;
            HandleHealthChanged(healthSystem.CurrentHealth, healthSystem.MaxHealth);
        }

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            targetAlpha = 0f;
        }
    }

    private void OnDestroy()
    {
        if (healthSystem != null)
            healthSystem.OnHealthChanged -= HandleHealthChanged;
    }

    private void Update()
    {
        if (canvasGroup == null)
            return;

        canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, targetAlpha, fadeSpeed * Time.deltaTime);
    }

    private void HandleHealthChanged(float current, float max)
    {
        float ratio = max > 0f ? current / max : 0f;

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = ratio;
            healthBarFill.color = Color.Lerp(Color.red, Color.green, ratio);
        }

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";

        targetAlpha = ratio < hideThreshold ? 1f : 0f;
    }
}
