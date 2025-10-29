using UnityEngine;
using System.Collections.Generic;

public class TowerCompartmentGenerator : MonoBehaviour
{
    [Header("References")]
    public Transform pillarA;
    public Transform pillarB;
    public Transform pillarC;
    public Transform pillarD;

    [Header("Prefabs")]
    public GameObject centerCubePrefab;
    public GameObject[] platformPrefabs;

    [Header("Generation Settings")]
    public int numCompartments = 10;
    public float compartmentHeight = 6f;
    public float heightStepVariance = 0.5f;

    [Header("Platform Rules")]
    public int minPlatformsPerCompartment = 2;
    public int maxPlatformsPerCompartment = 5;
    public float platformOffsetFromCube = 2f;

    [Header("Platform Variance")]
    public Vector2 verticalVarianceRange = new Vector2(0f, 1.5f);
    public Vector2 horizontalVarianceRange = new Vector2(0f, 2f);

    [Header("Randomization")]
    public int seed = 0;
    public bool randomizeSeed = true;

    private Vector3 towerCenter;
    private Vector3 towerSize;

    void Start()
    {
        GenerateTower();
    }

    public void GenerateTower()
    {
        if (randomizeSeed)
            seed = Random.Range(0, 999999);
        Random.InitState(seed);

        if (!pillarA || !pillarB || !pillarC || !pillarD)
        {
            Debug.LogError("Please assign all 4 pillar references!");
            return;
        }

        // ?? Compute bounds from pillar positions
        Vector3 min = new Vector3(
            Mathf.Min(pillarA.position.x, pillarB.position.x, pillarC.position.x, pillarD.position.x),
            Mathf.Min(pillarA.position.y, pillarB.position.y, pillarC.position.y, pillarD.position.y),
            Mathf.Min(pillarA.position.z, pillarB.position.z, pillarC.position.z, pillarD.position.z)
        );

        Vector3 max = new Vector3(
            Mathf.Max(pillarA.position.x, pillarB.position.x, pillarC.position.x, pillarD.position.x),
            Mathf.Max(pillarA.position.y, pillarB.position.y, pillarC.position.y, pillarD.position.y),
            Mathf.Max(pillarA.position.z, pillarB.position.z, pillarC.position.z, pillarD.position.z)
        );

        towerCenter = (min + max) / 2f;
        towerSize = max - min;

        float currentHeight = 0f;

        for (int i = 0; i < numCompartments; i++)
        {
            float yOffset = currentHeight + Random.Range(-heightStepVariance, heightStepVariance);
            Vector3 cubePos = towerCenter + Vector3.up * yOffset;

            // Create the main cube (can be replaced by prefab variant later)
            GameObject cube = Instantiate(centerCubePrefab, cubePos, Quaternion.identity, transform);
            cube.transform.localScale = new Vector3(towerSize.x * 0.9f, compartmentHeight, towerSize.z * 0.9f);

            // Generate platforms around the cube
            GeneratePlatformsAroundCube(cube.transform, i, yOffset);

            currentHeight += compartmentHeight;
        }
    }

    private void GeneratePlatformsAroundCube(Transform cube, int levelIndex, float baseHeight)
    {
        int numPlatforms = Random.Range(minPlatformsPerCompartment, maxPlatformsPerCompartment + 1);

        for (int i = 0; i < numPlatforms; i++)
        {
            if (platformPrefabs.Length == 0) continue;

            GameObject platformPrefab = platformPrefabs[Random.Range(0, platformPrefabs.Length)];

            // Pick a random face direction (N/S/E/W)
            int face = Random.Range(0, 4);
            Vector3 dir = Vector3.zero;
            float faceAngle = 0f;
            bool isZAligned = false;
            switch (face)
            {
                case 0: dir = Vector3.forward; faceAngle = 0; isZAligned = true; break;   // North (Z+)
                case 1: dir = Vector3.right; faceAngle = 90; isZAligned = false; break; // East (X+)
                case 2: dir = Vector3.back; faceAngle = 180; isZAligned = true; break; // South (Z-)
                case 3: dir = Vector3.left; faceAngle = 270; isZAligned = false; break;// West (X-)
            }

            // Random height variation
            float yVariance = Random.Range(verticalVarianceRange.x, verticalVarianceRange.y) * (Random.value > 0.5f ? 1 : -1);

            // Random horizontal scatter along the side of the cube
            float hVariance = Random.Range(horizontalVarianceRange.x, horizontalVarianceRange.y) * (Random.value > 0.5f ? 1 : -1);

            // Compute base side offset
            Vector3 pos = cube.position + Vector3.up * yVariance + dir * ((towerSize.x / 2f) + platformOffsetFromCube);

            // Apply scatter along the side (X or Z depending on orientation)
            if (isZAligned)
                pos += Vector3.right * hVariance;  // Scatter left/right along X when facing N/S
            else
                pos += Vector3.forward * hVariance; // Scatter forward/back along Z when facing E/W

            // Instantiate and parent to the tower root
            GameObject platform = Instantiate(platformPrefab, pos, Quaternion.Euler(0, faceAngle, 0), transform);
            platform.transform.localScale = platformPrefab.transform.localScale;

            platform.name = $"Platform_{levelIndex}_{i}";
        }
    }


}
