using UnityEngine;
using System.Collections;

public class JumperEnemy : BaseEnemy
{
    [Header("Jumper")]
    [SerializeField] private float hopInterval = 1.5f;
    [SerializeField] private float hopHorizontal = 1.2f;
    [SerializeField] private float hopVertical = 4f;
    [SerializeField] private float alertRange = 4f; // if player is near, shorter interval
    [SerializeField] private Transform playerTransform; // optional

    private float nextHopTime = 0f;
    private bool facingRight = true;

    protected override void Awake()
    {
        base.Awake();
        
        nextHopTime = Time.time + Random.Range(0f, hopInterval);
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
        bool grounded = IsGrounded();
        float interval = hopInterval;
        if (playerTransform != null)
        {
            float d = Vector2.Distance(new Vector2(playerTransform.position.x, playerTransform.position.y), new Vector2(transform.position.x, transform.position.y));
            if (d <= alertRange) interval *= 0.5f;
            facingRight = (playerTransform.position.x > transform.position.x);
        }

        if (grounded && Time.time >= nextHopTime)
        {
            Vector2 kb = new Vector2((facingRight ? 1 : -1) * hopHorizontal, hopVertical);
            rb.linearVelocity = new Vector3(kb.x, kb.y, 0f);
            nextHopTime = Time.time + interval;
        }
    }
}
