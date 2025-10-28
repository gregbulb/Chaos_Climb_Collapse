using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public abstract class BaseEnemy : MonoBehaviour
{
    public enum EnemyState { Idle, Patrol, Alert, Hurt, Dead }

    [Header("Core")]
    [SerializeField] protected float maxHealth = 10f;
    [SerializeField] protected float damageToPlayer = 1f;
    [SerializeField] protected LayerMask groundMask;
    [SerializeField] protected float groundCheckRadius = 0.1f;
    [SerializeField] protected Vector3 groundCheckOffset = new Vector3(0, -0.6f, 0);
    [SerializeField] protected float zLock = 0f; // keep Z locked at this value

    [Header("Contact")]
    [SerializeField] protected string playerTag = "Player";
    [SerializeField] protected float touchInvulnerableTime = 0.25f; // avoid repeated hits

    [Header("VFX / SFX (optional)")]
    [SerializeField] protected GameObject deathPrefab;
    [SerializeField] protected ParticleSystem hitParticles;

    protected Rigidbody rb;
    protected Collider col;
    protected float health;
    protected EnemyState state = EnemyState.Patrol;
    protected float lastTouchTime = -999f;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
        //rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezePositionZ;
        health = maxHealth;
    }

    protected virtual void FixedUpdate()
    {
        // Force z lock to avoid drifting into 3D
        if (rb != null)
        {
            Vector3 pos = transform.position;
            pos.z = zLock;
            transform.position = pos;
        }

        if (state == EnemyState.Dead) return;

        UpdateBehaviour(); // implemented by child classes
    }

    // each enemy implements this to perform its logic and set velocities
    protected abstract void UpdateBehaviour();

    #region Health / Damage
    public virtual void TakeDamage(float dmg, Vector2 knockback, float stunDuration = 0.1f)
    {
        if (state == EnemyState.Dead) return;

        health -= dmg;
        if (hitParticles != null) hitParticles.Play();

        if (health <= 0f)
        {
            Die();
            return;
        }

        // apply knockback
        if (rb != null)
        {
            Vector3 kb = new Vector3(knockback.x, knockback.y, 0f);
            rb.linearVelocity = kb;
        }

        if (stunDuration > 0f)
            StartCoroutine(TemporaryHurt(stunDuration));
    }

    protected virtual IEnumerator TemporaryHurt(float secs)
    {
        state = EnemyState.Hurt;
        yield return new WaitForSeconds(secs);
        if (state != EnemyState.Dead) state = EnemyState.Patrol;
    }

    protected virtual void Die()
    {
        state = EnemyState.Dead;
        // play death effect
        if (deathPrefab != null)
            Instantiate(deathPrefab, transform.position, Quaternion.identity);
        // disable collider & visuals
        if (col) col.enabled = false;

        if (ScoreAndComboManager.Instance != null)
            ScoreAndComboManager.Instance.RegisterKill(transform.position);

        // fade/disable sprite or destroy
        Destroy(gameObject, 0.1f);
    }
    #endregion

    #region Contact with player
    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag(playerTag))
        {
            // damage the player if they don't have invulnerability window
            if (Time.time - lastTouchTime > touchInvulnerableTime)
            {
                lastTouchTime = Time.time;
                //var player = collision.collider.GetComponentInParent<MonoBehaviour>(); // generic
                // Attempt to call a damage method if present

                AbilityModule moduleObject = collision.collider.GetComponent<AbilityModuleManager>().GetModuleWithName("Dash");
                
                DashModule module = moduleObject as DashModule;

                if (!module.m_IsDashing)
                {
                    PlayerStats.Instance.TakeDamage(damageToPlayer);
                }
            }
        }
    }
    #endregion

    #region Helpers
    protected bool IsGrounded()
    {
        Vector3 center = transform.TransformPoint(groundCheckOffset);
        Collider[] hits = Physics.OverlapSphere(center, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
        return hits != null && hits.Length > 0;
    }

    protected bool IsTouchingLayerMask(LayerMask mask, float radiusMultiplier = 1f)
    {
        // small check using collider bounds center
        Vector3 c = transform.position + groundCheckOffset;
        Collider[] hits = Physics.OverlapSphere(c, groundCheckRadius * radiusMultiplier, mask, QueryTriggerInteraction.Collide);
        return hits != null && hits.Length > 0;
    }
    #endregion

    // debug gizmos
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + groundCheckOffset, groundCheckRadius);
    }
}

