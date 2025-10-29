using System.Collections.Generic;
using UnityEngine;

public class PlatformCollapseManager : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public LayerMask platformLayer;

    [Header("Collapse Settings")]
    public float collapseRange = 15f;
    public int minPlatformsToCollapse = 1;
    public int maxPlatformsToCollapse = 3;
    public float destroyDelay = 3f;
    public float collapseForce = 4f;

    [Header("Warning FX")]
    public float warningDuration = 1.5f;       // How long it shakes/flashes before falling
    public float shakeIntensity = 0.1f;        // Position jitter
    public float flashSpeed = 8f;              // Color flashing speed
    public Color flashColor = Color.red;       // Warning color
    public GameObject destructionFX;

    [Header("Debug")]
    public bool autoTrigger = false;
    public float autoTriggerInterval = 5f;
    private float timer;

    private readonly List<GameObject> warningPlatforms = new List<GameObject>();

    void Update()
    {
        if (autoTrigger)
        {
            timer += Time.deltaTime;
            if (timer >= autoTriggerInterval)
            {
                timer = 0;
                TriggerCollapse();
            }
        }
    }

    public void TriggerCollapse()
    {
        if (!player) return;

        Collider[] hits = Physics.OverlapSphere(player.position, collapseRange, platformLayer);
        List<GameObject> validPlatforms = new List<GameObject>();

        foreach (var hit in hits)
        {
            GameObject platform = hit.gameObject;
            if (IsPlayerOnPlatform(platform))
                continue;
            validPlatforms.Add(platform);
        }

        if (validPlatforms.Count == 0) return;

        int count = Random.Range(minPlatformsToCollapse, Mathf.Min(maxPlatformsToCollapse + 1, validPlatforms.Count));

        for (int i = 0; i < count; i++)
        {
            GameObject target = validPlatforms[Random.Range(0, validPlatforms.Count)];
            validPlatforms.Remove(target);
            StartCoroutine(WarningAndCollapse(target));
        }
    }

    private System.Collections.IEnumerator WarningAndCollapse(GameObject platform)
    {
        if (!platform) yield break;
        warningPlatforms.Add(platform);

        float elapsed = 0f;
        Vector3 originalPos = platform.transform.position;
        Renderer rend = platform.GetComponentInChildren<Renderer>();
        Color baseColor = rend ? rend.material.color : Color.white;

        // Shake + Flash loop
        while (elapsed < warningDuration)
        {
            elapsed += Time.deltaTime;

            // Shake
            platform.transform.position = originalPos + Random.insideUnitSphere * shakeIntensity;

            // Flash color
            if (rend)
            {
                float t = Mathf.PingPong(Time.time * flashSpeed, 1f);
                rend.material.color = Color.Lerp(baseColor, flashColor, t);
            }

            yield return null;
        }

        // Restore color + position
        if (rend) rend.material.color = baseColor;
        platform.transform.position = originalPos;
        warningPlatforms.Remove(platform);

        // Collapse it
        CollapsePlatform(platform);
    }

    private void CollapsePlatform(GameObject platform)
    {
        if (!platform) return;

        platform.transform.SetParent(null);

        if (destructionFX)
            Instantiate(destructionFX, platform.transform.position, Quaternion.identity);

        Collider col = platform.GetComponent<Collider>();
        if (col) col.enabled = false;

        Rigidbody rb = platform.GetComponent<Rigidbody>();
        if (!rb) rb = platform.AddComponent<Rigidbody>();

        rb.useGravity = true;
        rb.isKinematic = false;
        rb.AddForce(Vector3.down * collapseForce, ForceMode.VelocityChange);

        Destroy(platform, destroyDelay);
    }

    private bool IsPlayerOnPlatform(GameObject platform)
    {
        RaycastHit hit;
        if (Physics.Raycast(player.position, Vector3.down, out hit, 2f))
        {
            return hit.collider.gameObject == platform;
        }
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (!player) return;
        Gizmos.color = new Color(1f, 0.3f, 0f, 0.25f);
        Gizmos.DrawSphere(player.position, collapseRange);
    }
}
