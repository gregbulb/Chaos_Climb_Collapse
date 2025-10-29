using System.Collections.Generic;
using UnityEngine;

public class FallingObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;                        // Player to track
    public Camera mainCamera;                        // For top-of-screen spawn height (optional override)

    [Header("Spawn Settings")]
    public GameObject[] obstaclePrefabs;             // Prefabs to spawn
    public float horizontalRange = 10f;              // How far left/right from player to spawn
    public float spawnHeightOffset = 5f;             // Distance above top of camera view
    public int minObstacles = 1;
    public int maxObstacles = 3;

    [Header("Lifetime Settings")]
    public float obstacleLifetime = 5f;              // Destroy or deactivate after this many seconds
    public bool useObjectPooling = false;            // Future optimization option (not required yet)

    [Header("Auto Spawn (for testing)")]
    public bool autoSpawn = false;
    public float autoSpawnInterval = 3f;

    private float autoTimer = 0f;

    void Update()
    {
        if (autoSpawn)
        {
            autoTimer += Time.deltaTime;
            if (autoTimer >= autoSpawnInterval)
            {
                autoTimer = 0;
                SpawnObstacles();
            }
        }
    }

    public void SpawnObstacles()
    {
        if (!player || obstaclePrefabs.Length == 0)
            return;

        // Determine base spawn position above camera
        float spawnY = player.position.y + spawnHeightOffset;
        if (mainCamera)
        {
            float camTop = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1.1f, mainCamera.nearClipPlane)).y;
            spawnY = camTop + spawnHeightOffset;
        }

        // Determine how many obstacles to spawn this time
        int count = Random.Range(minObstacles, maxObstacles + 1);

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 spawnPos = new Vector3(
                player.position.x + Random.Range(-horizontalRange, horizontalRange),
                spawnY,
                player.position.z // same Z (no depth change)
            );

            GameObject obstacle = Instantiate(prefab, spawnPos, Quaternion.identity);

            Rigidbody rb = obstacle.GetComponent<Rigidbody>();
            if (!rb)
            {
                rb = obstacle.AddComponent<Rigidbody>();
                rb.useGravity = true;
            }

            // Optional: add some random spin for visual interest
            rb.angularVelocity = Random.insideUnitSphere * 2f;

            // Destroy after lifetime
            Destroy(obstacle, obstacleLifetime);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!player) return;

        Gizmos.color = new Color(0f, 0.5f, 1f, 0.25f);
        Vector3 topPos = player.position + Vector3.up * spawnHeightOffset;
        Gizmos.DrawCube(topPos, new Vector3(horizontalRange * 2f, 1f, 1f));
    }
}
