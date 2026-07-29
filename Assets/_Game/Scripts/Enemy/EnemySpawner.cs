using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Spawns enemies at random NavMesh positions near the player.
/// Respawns enemies on death up to a maximum count.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField]
    private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField]
    private int maxEnemies = 5;

    [SerializeField]
    private int initialCount = 3;

    [SerializeField]
    private float spawnInterval = 8f;

    [SerializeField]
    private float minSpawnDistance = 10f;

    [SerializeField]
    private float maxSpawnDistance = 25f;

    [Header("NavMesh")]
    [SerializeField]
    private float navMeshSampleRadius = 15f;

    [Header("Debug")]
    [SerializeField]
    private bool showDebug = true;

    private Transform player;
    private float spawnTimer;
    private int totalSpawned;

    private void Start()
    {
        FindPlayer();

        if (player == null)
        {
            Debug.LogWarning("[Spawner] No player found. Disabling spawner.", gameObject);
            enabled = false;
            return;
        }

        if (enemyPrefab == null)
        {
            Debug.LogWarning("[Spawner] No enemy prefab assigned. Disabling spawner.", gameObject);
            enabled = false;
            return;
        }

        Debug.Log($"[Spawner] Active. Player: '{player.name}' at {player.position}. " +
            $"Settings: max={maxEnemies}, initial={initialCount}, interval={spawnInterval}s, " +
            $"range={minSpawnDistance}-{maxSpawnDistance}m", gameObject);

        for (int i = 0; i < initialCount; i++)
            SpawnEnemy();

        spawnTimer = spawnInterval;

        Debug.Log($"[Spawner] Initial spawn complete. {totalSpawned} enemies created.", gameObject);
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            return;
        }

        int alive = CountAliveEnemies();

        if (alive >= maxEnemies)
            return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
            return;

        Vector3 spawnPos;

        if (!FindSpawnPosition(out spawnPos))
        {
            if (showDebug)
                Debug.LogWarning($"[Spawner] Could not find valid spawn position after 10 attempts. " +
                    $"Player at {player.position}, range {minSpawnDistance}-{maxSpawnDistance}m.", gameObject);
            return;
        }

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        enemy.name = $"Enemy_{totalSpawned + 1}";
        totalSpawned++;

        DisableEnemyCameras(enemy);

        GameEvents.OnEnemySpawned(enemy.transform, spawnPos);

        int alive = CountAliveEnemies();

        if (showDebug)
            Debug.Log($"[Spawner] Spawned '{enemy.name}' at {spawnPos}. " +
                $"Distance from player: {Vector3.Distance(spawnPos, player.position):F1}m. " +
                $"Alive: {alive}/{maxEnemies}", enemy);
    }

    private bool FindSpawnPosition(out Vector3 position)
    {
        position = Vector3.zero;

        for (int attempt = 0; attempt < 10; attempt++)
        {
            float angle = Random.Range(0f, 360f);
            float distance = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward * distance;
            Vector3 candidate = player.position + dir;
            candidate.y = player.position.y;

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
                continue;

            candidate = hit.position;
            float finalDist = Vector3.Distance(candidate, player.position);

            if (finalDist < minSpawnDistance * 0.8f || finalDist > maxSpawnDistance * 1.2f)
                continue;

            if (!IsPositionClear(candidate))
                continue;

            position = candidate;
            return true;
        }

        return false;
    }

    private bool IsPositionClear(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(position, 1.5f);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Player") || hits[i].CompareTag("Enemy"))
                return false;
        }

        return true;
    }

    private int CountAliveEnemies()
    {
        int count = 0;

        foreach (HealthSystem hs in HealthSystem.AllInstances)
        {
            if (hs.IsAlive && hs.GetComponent<EnemyController>() != null)
                count++;
        }

        return count;
    }

    private void FindPlayer()
    {
        GameObject go = GameObject.FindGameObjectWithTag("Player");

        if (go != null)
            player = go.transform;
    }

    /// <summary>
    /// Desactiva todas las cámaras en el enemigo y sus hijos.
    /// Evita que la cámara del enemigo compita con la cámara principal del jugador.
    /// </summary>
    private void DisableEnemyCameras(GameObject enemy)
    {
        Camera[] enemyCameras = enemy.GetComponentsInChildren<Camera>(true);
        foreach (Camera cam in enemyCameras)
        {
            if (cam != null && cam.enabled)
            {
                cam.enabled = false;
                if (showDebug)
                    Debug.Log($"[Spawner] Desactivada cámara en '{cam.gameObject.name}' del enemigo '{enemy.name}'.", enemy);
            }
        }

        // También desactivar AudioListener en hijos por si acaso
        AudioListener[] listeners = enemy.GetComponentsInChildren<AudioListener>(true);
        foreach (AudioListener listener in listeners)
        {
            if (listener != null && listener.enabled)
            {
                listener.enabled = false;
            }
        }
    }
}
