using UnityEngine;

public class FlyerEnemy : BaseEnemy
{
    [Header("Flyer")]
    [SerializeField] private float hoverSpeed = 2f;
    [SerializeField] private float hoverAmplitude = 0.6f;
    [SerializeField] private float hoverFrequency = 1f;
    [SerializeField] private float patrolDistance = 3f;
    [SerializeField] private bool chasePlayer = true;
    [SerializeField] private float chaseRange = 6f;
    [SerializeField] private Transform playerTransform;

    private Vector3 homePos;
    private float t;

    protected override void Awake()
    {
        base.Awake();
        homePos = transform.position;
        
    }

    public void Start()
    {
        if (playerTransform == null)
        {
            GameObject p = GameManager.Instance.Player;
            if (p) playerTransform = p.transform;
        }
    }

    protected override void UpdateBehaviour()
    {
        t += Time.fixedDeltaTime * hoverFrequency;
        Vector3 target = homePos + Vector3.right * Mathf.Sin(Time.time * hoverSpeed) * patrolDistance;
        // hover sine for vertical
        float vy = Mathf.Sin(t) * hoverAmplitude;

        if (chasePlayer && playerTransform != null)
        {
            float d = Vector2.Distance(new Vector2(playerTransform.position.x, playerTransform.position.y), new Vector2(transform.position.x, transform.position.y));
            if (d <= chaseRange)
            {
                target = new Vector3(playerTransform.position.x, playerTransform.position.y, zLock);
            }
        }

        Vector3 dir = (target - transform.position);
        dir.z = 0f;
        Vector3 vel = dir.normalized * hoverSpeed;
        vel.y = vy;
        rb.linearVelocity = new Vector3(vel.x, vel.y, 0f);
    }
}
