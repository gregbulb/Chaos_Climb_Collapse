using UnityEngine;

public class GhostEnemy : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Behavior")]
    [SerializeField] private float normalSpeed = 5f;
    [SerializeField] private float catchUpSpeed = 12f;
    [SerializeField] private float followDistance = 1.5f;
    [SerializeField] private float maxCatchUpDistance = 8f;
    [SerializeField] private float catchUpStopDistance = 3f;
    [SerializeField] private float lifeDuration = 10f;
    [SerializeField] private float zLock = 0f;
    [SerializeField] private float touchRadius = 0.6f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Avoidance")]
    [SerializeField] private float avoidanceRadius = 1.2f;       // how far to sense other ghosts
    [SerializeField] private float avoidanceStrength = 2f;       // how strongly to push away
    [SerializeField] private LayerMask ghostLayer;               // assign Ghost layer for detection

    [Header("VFX / SFX")]
    [SerializeField] private GameObject deathEffect;

    private float spawnTime;

    private void Start()
    {
        if (player == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        spawnTime = Time.time;
    }

    private void Update()
    {
        if (player == null) return;

        // Calculate current distance to player
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Determine desired speed
        float currentSpeed = (distanceToPlayer > maxCatchUpDistance)
            ? catchUpSpeed
            : (distanceToPlayer > catchUpStopDistance ? normalSpeed : normalSpeed * 0.75f);

        // Desired follow target (behind player)
        Vector3 targetPos = player.position - player.right * followDistance;
        targetPos.z = zLock;

        // Add simple avoidance from other ghosts
        Vector3 avoidanceOffset = ComputeAvoidanceOffset();

        // Move toward target with avoidance
        Vector3 moveDir = (targetPos + avoidanceOffset - transform.position).normalized;
        transform.position += moveDir * currentSpeed * Time.deltaTime;

        // Lock z
        transform.position = new Vector3(transform.position.x, transform.position.y, zLock);

        // Lifetime expiration
        if (Time.time - spawnTime > lifeDuration)
        {
            Die();
            return;
        }

        // Player touch = instant death
        Collider[] hits = Physics.OverlapSphere(transform.position, touchRadius, playerLayer);
        if (hits.Length > 0)
        {
            PlayerStats.Instance.TakeDamage(PlayerStats.Instance.MaxHealth);
            Die();
        }
    }

    private Vector3 ComputeAvoidanceOffset()
    {
        Collider[] nearby = Physics.OverlapSphere(transform.position, avoidanceRadius, ghostLayer);
        if (nearby.Length == 0) return Vector3.zero;

        Vector3 avoidance = Vector3.zero;
        foreach (var other in nearby)
        {
            if (other.transform == transform) continue;
            Vector3 away = transform.position - other.transform.position;
            float dist = away.magnitude;
            if (dist > 0.001f)
                avoidance += away.normalized / dist; // weighted by distance
        }

        return avoidance.normalized * avoidanceStrength;
    }

    private void Die()
    {
        if (deathEffect != null)
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, touchRadius);

        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, avoidanceRadius);
    }
}
