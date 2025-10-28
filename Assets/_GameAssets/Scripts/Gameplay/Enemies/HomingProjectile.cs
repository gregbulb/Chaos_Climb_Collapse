using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifetime = 6f;

    [Header("FX")]
    [SerializeField] private GameObject impactEffectPrefab;

    private Transform player;
    private Rigidbody rb;
    private float spawnTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        player = GameManager.Instance.Player.transform;
        spawnTime = Time.time;
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            // move forward if no target
            rb.linearVelocity = transform.forward * speed;
            return;
        }

        // basic homing logic
        Vector3 direction = (player.position - transform.position).normalized;
        Vector3 desiredDir = Vector3.Lerp(transform.forward, direction, rotationSpeed * Time.fixedDeltaTime).normalized;

        rb.linearVelocity = desiredDir * speed;
        transform.forward = desiredDir;

        // lifetime check
        if (Time.time - spawnTime >= lifetime)
            DestroySelf();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerStats.Instance.TakeDamage(damage);

            SpawnImpactFX();
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            // hit environment or other solid
            SpawnImpactFX();
            Destroy(gameObject);
        }
    }

    private void SpawnImpactFX()
    {
        if (impactEffectPrefab)
        {
            GameObject fx = Instantiate(impactEffectPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 2f);
        }
    }

    private void DestroySelf()
    {
        SpawnImpactFX();
        Destroy(gameObject);
    }
}
