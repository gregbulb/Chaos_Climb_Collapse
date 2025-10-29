using UnityEngine;

[System.Serializable]
public class WeightedPrefab
{
    public GameObject prefab;
    [Range(0f, 1f)] public float weight = 1f;
}

public class RandomSpawn : MonoBehaviour
{
    [Header("Spawn Settings")]
    [Range(0f, 1f)] public float spawnChance = 0.5f; // overall probability to spawn
    public WeightedPrefab[] prefabs;
    public Transform spawnPoint; // where to spawn (assign a point on the platform)

    private void Start()
    {
        TrySpawn();
    }

    void TrySpawn()
    {
        if (Random.value > spawnChance || prefabs.Length == 0)
            return;

        GameObject chosenPrefab = GetWeightedRandomPrefab();
        if (chosenPrefab != null && spawnPoint != null)
        {
            GameObject SpawnedItem = Instantiate(chosenPrefab, spawnPoint.position, spawnPoint.rotation);
            SpawnedItem.transform.parent = spawnPoint.transform;
        }

    }

    GameObject GetWeightedRandomPrefab()
    {
        float totalWeight = 0f;
        foreach (var p in prefabs)
            totalWeight += p.weight;

        float randomValue = Random.value * totalWeight;
        float current = 0f;

        foreach (var p in prefabs)
        {
            current += p.weight;
            if (randomValue <= current)
                return p.prefab;
        }
        return null;
    }
}
