using UnityEngine;

/// <summary>
/// Bridges HealthSystem events to Animator triggers for enemies.
/// Handles damage and death animations, disables components on death.
/// </summary>
[RequireComponent(typeof(HealthSystem))]
public class EnemyAnimationBridge : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private EnemyController enemyController;

    [SerializeField]
    private EnemyCombat enemyCombat;

    [SerializeField]
    private EnemyMovement enemyMovement;

    private HealthSystem healthSystem;

    private void Awake()
    {
        healthSystem = GetComponent<HealthSystem>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();
        if (enemyCombat == null)
            enemyCombat = GetComponent<EnemyCombat>();
        if (enemyMovement == null)
            enemyMovement = GetComponent<EnemyMovement>();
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

        if (enemyController != null)
            enemyController.enabled = false;

        if (enemyCombat != null)
            enemyCombat.enabled = false;

        if (enemyMovement != null)
            enemyMovement.Stop();
    }
}
