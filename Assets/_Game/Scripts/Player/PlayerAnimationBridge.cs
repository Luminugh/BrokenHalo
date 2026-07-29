using UnityEngine;

/// <summary>
/// Bridges HealthSystem events to Animator triggers for the player.
/// Handles damage and death animations, disables movement/combat on death.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
public class PlayerAnimationBridge : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private PlayerMovement playerMovement;

    [SerializeField]
    private PlayerCombat playerCombat;

    [SerializeField]
    private CameraController camara;

    private HealthSystem healthSystem;

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (playerMovement == null)
            playerMovement = GetComponent<PlayerMovement>();
        if (playerCombat == null)
            playerCombat = GetComponent<PlayerCombat>();
        if (camara == null)
        {
            Transform camTransform = transform.Find("Camara");
            if (camTransform != null)
                camara = camTransform.GetComponent<CameraController>();
            if (camara == null)
                camara = GetComponentInChildren<CameraController>();
        }
    }

    private void OnEnable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDamaged += HandleDamaged;
            healthSystem.OnDeath += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDamaged -= HandleDamaged;
            healthSystem.OnDeath -= HandleDeath;
        }
    }

    private void HandleDamaged()
    {
        if (animator != null)
            animator.SetTrigger("TakeDamage");
    }

    private void HandleDeath()
    {
        if (animator != null)
            animator.SetTrigger("Die");

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (playerCombat != null)
            playerCombat.enabled = false;

        if (camara != null)
            camara.LoseTarget();
    }
}
