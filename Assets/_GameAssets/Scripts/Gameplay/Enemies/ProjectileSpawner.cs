using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private HomingProjectile projectilePrefab;
    [SerializeField] private float spawnDistance = 2f;            // Max radius (horizontal range)
    [SerializeField] private float minSpawnDistance = 1f;         // Min radius
    [SerializeField] private float spawnHeightOffset = 1f;
    [SerializeField] private LayerMask obstacleMask;

    [Header("Spawn Search Settings")]
    [SerializeField] private int maxSpawnAttempts = 10;           // How many random tries to find a valid spot

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;
    private Vector3 lastSpawnPos;

    public void SpawnProjectile()
    {
        if (projectilePrefab == null) return;
        Transform playerTransform = GameManager.Instance.Player.transform;
        Vector3 playerPos = playerTransform.position + Vector3.up * spawnHeightOffset;

        Vector3 spawnPos = Vector3.zero;
        bool foundSpot = false;

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            // Random point along X (horizontal) and Y (vertical) only — keep Z = 0
            float randX = Random.Range(-spawnDistance, spawnDistance);
            float randY = Random.Range(-spawnDistance * 0.5f, spawnDistance * 0.5f);
            Vector3 testPos = new Vector3(playerPos.x + randX, playerPos.y + randY, 0f);

            // Skip if too close to player
            if (Vector3.Distance(playerPos, testPos) < minSpawnDistance)
                continue;

            // Check free space
            if (!Physics.CheckSphere(testPos, 0.3f, obstacleMask, QueryTriggerInteraction.Ignore))
            {
                // Check line of sight to player
                if (!Physics.Linecast(playerPos, testPos, obstacleMask, QueryTriggerInteraction.Ignore))
                {
                    spawnPos = testPos;
                    foundSpot = true;
                    break;
                }
            }
        }

        if (!foundSpot)
        {
            Debug.LogWarning("No free space found to spawn projectile!");
            return;
        }

        // Face the player
        Vector3 dirToPlayer = (playerTransform.position - spawnPos).normalized;
        HomingProjectile newProjectile = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(dirToPlayer));
        lastSpawnPos = spawnPos;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;

        Transform playerTransform = GameManager.Instance?.Player?.transform;
        if (playerTransform == null) return;

        Vector3 center = playerTransform.position + Vector3.up * spawnHeightOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, spawnDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, minSpawnDistance);

        if (lastSpawnPos != Vector3.zero)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(lastSpawnPos, 0.3f);
        }
    }
#endif
}


