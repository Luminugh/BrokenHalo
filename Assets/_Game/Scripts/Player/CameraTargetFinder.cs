using UnityEngine;

/// <summary>
/// Finds and validates the camera's follow target (the player).
/// Searches hierarchically, by tag, and validates that the target is not an enemy.
/// </summary>
/// <remarks>
/// Attach this component alongside <see cref="CameraController"/> on the camera GameObject.
/// The target is cached and validated to prevent the camera from following enemies.
/// </remarks>
public class CameraTargetFinder : MonoBehaviour
{
    [Header("Target")]
    [SerializeField]
    [Tooltip("Explicit target transform. If empty, auto-discovery is used.")]
    private Transform target;

    private Transform playerTransform;
    private PlayerMovement playerMovementScript;
    private bool isTargetEnemy;
    private bool targetIntentionallyLost;

    /// <summary>
    /// Gets the current camera follow target.
    /// </summary>
    public Transform Target => target;

    /// <summary>
    /// Gets the cached direct reference to the player transform.
    /// </summary>
    public Transform PlayerTransform => playerTransform;

    /// <summary>
    /// Gets the cached PlayerMovement component on the player.
    /// </summary>
    public PlayerMovement PlayerMovementScript => playerMovementScript;

    /// <summary>
    /// Gets a value indicating whether the current target is an enemy.
    /// </summary>
    public bool IsTargetEnemy => isTargetEnemy;

    /// <summary>
    /// Gets a value indicating whether the target was intentionally lost (e.g. player death).
    /// </summary>
    public bool TargetIntentionallyLost => targetIntentionallyLost;

    /// <summary>
    /// Attempts to find a valid player target using hierarchical search and tag matching.
    /// </summary>
    public void DiscoverTarget()
    {
        if (target != null)
        {
            CachePlayerReferences();
            return;
        }

        FindTargetByHierarchy();

        if (target == null)
        {
            FindTargetByTag();
        }

        if (target == null)
        {
            Debug.LogWarning("[CameraTargetFinder] No valid Player target found. Camera will rotate in place.");
        }
        else
        {
            CachePlayerReferences();
        }
    }

    /// <summary>
    /// Intentionally loses the current target (e.g. when the player dies).
    /// The camera stays in its current position without seeking other objects.
    /// </summary>
    public void LoseTarget()
    {
        target = null;
        targetIntentionallyLost = true;
        Debug.Log("[CameraTargetFinder] Target lost. Camera remains in current position.");
    }

    /// <summary>
    /// Attempts to recover the player target using the cached direct reference.
    /// </summary>
    /// <returns><see langword="true"/> if the target was recovered; otherwise, <see langword="false"/>.</returns>
    public bool TryRecoverTarget()
    {
        if (playerTransform != null && playerTransform.gameObject.activeInHierarchy)
        {
            target = playerTransform;
            targetIntentionallyLost = false;
            isTargetEnemy = false;
            playerMovementScript = target.GetComponent<PlayerMovement>();
            Debug.Log("[CameraTargetFinder] Target recovered from direct player reference.");
            return true;
        }
        return false;
    }

    /// <summary>
    /// Validates whether the current target is an enemy and caches the result.
    /// </summary>
    public void ValidateTarget()
    {
        if (target != null)
            isTargetEnemy = target.GetComponent<EnemyController>() != null;
        else
            isTargetEnemy = false;
    }

    /// <summary>
    /// Restores the target to the player if it was incorrectly set to an enemy.
    /// </summary>
    /// <returns><see langword="true"/> if the target was restored; otherwise, <see langword="false"/>.</returns>
    public bool RestoreTargetIfEnemy()
    {
        if (target != null && isTargetEnemy)
        {
            Debug.LogWarning("[CameraTargetFinder] Target detected as enemy. Restoring player reference.");
            if (playerTransform != null)
            {
                target = playerTransform;
                isTargetEnemy = false;
                playerMovementScript = target.GetComponent<PlayerMovement>();
                return true;
            }
            else
            {
                target = null;
                isTargetEnemy = false;
                return false;
            }
        }
        return false;
    }

    /// <summary>
    /// Attempts to recover the target if it was lost and not intentionally set to null.
    /// </summary>
    public void RecoverIfLost()
    {
        if (target == null && playerTransform != null && !targetIntentionallyLost)
        {
            if (playerTransform.gameObject.activeInHierarchy)
            {
                target = playerTransform;
                isTargetEnemy = false;
                playerMovementScript = target.GetComponent<PlayerMovement>();
                Debug.Log("[CameraTargetFinder] Target recovered from direct player reference.");
            }
        }
    }

    private void FindTargetByHierarchy()
    {
        Transform current = transform;
        while (current.parent != null)
        {
            current = current.parent;
            if (current.name == "Player" || current.CompareTag("Player"))
            {
                target = current;
                Debug.Log("[CameraTargetFinder] Target found in hierarchy: " + target.name);
                break;
            }
        }
    }

    private void FindTargetByTag()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        foreach (GameObject player in players)
        {
            if (player.GetComponent<PlayerMovement>() != null &&
                player.GetComponent<EnemyController>() == null)
            {
                target = player.transform;
                ValidateTarget();
                Debug.Log("[CameraTargetFinder] Target found by tag and validated: " + target.name);
                break;
            }
        }
    }

    private void CachePlayerReferences()
    {
        ValidateTarget();
        playerMovementScript = target.GetComponent<PlayerMovement>();
        if (playerMovementScript == null)
        {
            Debug.LogWarning("[CameraTargetFinder] No PlayerMovement found on target. Crouch offset will not work.");
        }
        else
        {
            playerTransform = target;
            Debug.Log("[CameraTargetFinder] Direct player reference cached: " + playerTransform.name);
        }
    }
}
