using UnityEngine;

public class WalkerEnemy : BaseEnemy
{
    [Header("Walker")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float turnOnEdgeDistance = 0.5f;
    [SerializeField] private float forwardCheckObstacleDistance = 1f;
    [SerializeField] private LayerMask obstacleMask;

    private int facing = 1; // +1 right, -1 left

    protected override void Awake()
    {
        base.Awake();
        // optional initial facing based on scale
        facing = transform.localScale.x >= 0 ? 1 : -1;
    }

    protected override void UpdateBehaviour()
    {
        // simple forward movement along X
        Vector3 forward = new Vector3(facing, 0, 0);
        // check for ground ahead to avoid walking off cliffs
        Vector3 origin = transform.position + Vector3.right * facing * 0.5f + Vector3.up * -0.3f;
        Vector3 downOrigin = origin;
        RaycastHit[] hits = Physics.SphereCastAll(downOrigin, 0.05f, Vector3.down, turnOnEdgeDistance, groundMask);
        bool groundAhead = hits != null && hits.Length > 0;

        // also check obstacle ahead with a small forward capsule / box
        bool obstacleAhead = Physics.Raycast(transform.position, forward, forwardCheckObstacleDistance, obstacleMask);

        if (!groundAhead || obstacleAhead)
        {
            // turn
            facing = -facing;
            FlipVisual();
            return;
        }

        // set velocity
        Vector3 vel = rb.linearVelocity;
        vel.x = facing * moveSpeed;
        rb.linearVelocity = new Vector3(vel.x, vel.y, 0f);
    }

    private void FlipVisual()
    {
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * facing;
        transform.localScale = s;
    }
}
