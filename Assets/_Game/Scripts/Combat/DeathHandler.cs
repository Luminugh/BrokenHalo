using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles death logic by subscribing to a <see cref="HealthSystem"/>.
/// For the Player: shows a Game Over panel.
/// For enemies: deactivates the GameObject.
/// </summary>
public class DeathHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private HealthSystem healthSystem;

    [SerializeField]
    [Tooltip("Optional direct reference to GameOverUI. Falls back to scene search if null.")]
    private GameOverUI gameOverUI;

    [Header("Settings")]
    [SerializeField]
    private bool isPlayer;

    [SerializeField]
    private float deathDelay = 1.5f;

    private bool subscribed;

    private void Awake()
    {
        if (healthSystem == null)
            healthSystem = GetComponent<HealthSystem>();
    }

    private void Start()
    {
        if (healthSystem == null)
        {
            Debug.LogWarning($"[DeathHandler] No HealthSystem found on {gameObject.name}. DeathHandler disabled.", gameObject);
            return;
        }

        healthSystem.OnDeath += HandleDeath;
        subscribed = true;

        if (isPlayer && gameOverUI == null)
            gameOverUI = FindObjectOfType<GameOverUI>();
    }

    private void OnDestroy()
    {
        if (subscribed && healthSystem != null)
            healthSystem.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        GameEvents.OnEntityDied(transform, transform.position);

        if (isPlayer)
            PlayerDeath();
        else
            EnemyDeath();
    }

    private void PlayerDeath()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Notificar a la cámara que pierda el target para que no busque enemigos
        CameraController playerCam = GetComponentInChildren<CameraController>();
        if (playerCam != null)
        {
            playerCam.LoseTarget();
        }
        else
        {
            // Buscar la cámara principal y perder su target
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                CameraController camScript = mainCam.GetComponent<CameraController>();
                if (camScript != null)
                {
                    camScript.LoseTarget();
                }
            }
        }

        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
        }
        else
        {
            Debug.LogWarning("[DeathHandler] No GameOverUI found. Reloading scene.");
            Invoke(nameof(ReloadScene), deathDelay);
        }
    }

    private void EnemyDeath()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
            col.enabled = false;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
            agent.isStopped = true;

        Destroy(gameObject, deathDelay);
    }

    private void Deactivate()
    {
        Destroy(gameObject);
    }

    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
