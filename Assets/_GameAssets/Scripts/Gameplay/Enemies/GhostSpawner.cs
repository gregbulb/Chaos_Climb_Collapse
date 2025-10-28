using UnityEngine;

public class GhostSpawner : MonoBehaviour
{
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnDistanceBehind = 4f;
    [SerializeField] private float zLock = 0f;

    private void Start()
    {
        if (player == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    [ContextMenu("Spawn Ghost")]
    public void SpawnGhost()
    {
        if (ghostPrefab == null || player == null) return;

        Vector3 spawnPos = player.position - player.right * spawnDistanceBehind;
        spawnPos.z = zLock;

        Instantiate(ghostPrefab, spawnPos, Quaternion.identity);
    }
}
