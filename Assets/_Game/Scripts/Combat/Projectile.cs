using UnityEngine;

/// <summary>
/// Moves a projectile forward, detects wall/obstacle collisions, and returns to pool
/// or destroys itself after a lifetime expires.
/// </summary>
/// <remarks>
/// The projectile performs a Raycast each physics frame to detect obstacles before moving.
/// If an obstacle is detected, the projectile is returned to the <see cref="ObjectPool"/>.
/// Set <see cref="obstacleLayers"/> in the Inspector to control which layers are treated as obstacles.
/// </remarks>
public class Projectile : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Speed in units per second.")]
    private float speed = 15f;

    [SerializeField]
    [Tooltip("Seconds before auto-destruction.")]
    private float lifetime = 5f;

    [SerializeField]
    [Tooltip("Layers that block the projectile (walls, floors, props).")]
    private LayerMask obstacleLayers = ~0;

    private float timer;

    /// <summary>
    /// Sets the projectile speed at runtime.
    /// </summary>
    /// <param name="newSpeed">Speed in units per second.</param>
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    private void OnEnable()
    {
        timer = 0f;
    }

    private void FixedUpdate()
    {
        float moveDistance = speed * Time.fixedDeltaTime;

        if (CheckObstacleCollision(moveDistance))
            return;

        transform.Translate(Vector3.forward * moveDistance);

        timer += Time.fixedDeltaTime;
        if (timer >= lifetime)
            ReturnOrDestroy();
    }

    /// <summary>
    /// Performs a Raycast to detect obstacles ahead and returns to pool on impact.
    /// </summary>
    /// <param name="maxDistance">Maximum distance to cast the ray.</param>
    /// <returns><see langword="true"/> if an obstacle was hit; otherwise, <see langword="false"/>.</returns>
    private bool CheckObstacleCollision(float maxDistance)
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance, obstacleLayers))
        {
            if (!hit.collider.isTrigger)
            {
                ReturnOrDestroy();
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Returns the projectile to the <see cref="ObjectPool"/> if one exists;
    /// otherwise destroys the GameObject.
    /// </summary>
    private void ReturnOrDestroy()
    {
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.Return(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
