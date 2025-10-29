using UnityEngine;

public class DropObstacleScript : MonoBehaviour
{
    [Header("Settings")]
    public LayerMask destroyLayers;
    public LayerMask playerLayer;
    public GameObject fxPrefab;

    private void OnTriggerEnter(Collider other)
    {
        int otherLayer = other.gameObject.layer;

        // Check if it's the player layer
        if ((playerLayer.value & (1 << otherLayer)) != 0)
        {
            // Example: "Do something" to player
            PlayerStats.Instance.TakeDamage(1f);

            SpawnFX();
            Destroy(gameObject);
        }
        // Check if it's in the destroyLayers mask
        else if ((destroyLayers.value & (1 << otherLayer)) != 0)
        {
            SpawnFX();
            Destroy(gameObject);
        }
    }

    void SpawnFX()
    {
        if (fxPrefab != null)
            Instantiate(fxPrefab, transform.position, Quaternion.identity);
    }
}