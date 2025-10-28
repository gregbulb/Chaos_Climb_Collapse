using UnityEngine;
using System.Collections;

public class PlayerStats : MonoBehaviour
{
    public delegate void OnHealthChangedDelegate();
    public OnHealthChangedDelegate onHealthChangedCallback;

    [SerializeField] private AbilityModuleManager m_ModuleManager;
    [SerializeField] private ControlledCapsuleCollider m_ControlledCollider;
    private AbilityModule moduleObject;
    public DashModule module;

    [Header("Damage / Knockback Settings")]
    [SerializeField] private float m_KnockbackForce = 12f;
    [SerializeField] private float m_InvulnerabilityDuration = 1.2f;
    [SerializeField] private float m_ControlLockoutDuration = 0.3f;
    [SerializeField] private ParticleSystem m_HurtEffectPrefab;
    [SerializeField] private SpriteRenderer m_PlayerSprite; // assign in inspector

    public GameObject HealParticle;
    public GameObject AddHeartParticle;

    private bool m_IsInvulnerable = false;
    private bool m_ControlsLocked = false;
    private GroundedCharacterController m_PlayerController;

    #region Singleton
    private static PlayerStats instance;
    public static PlayerStats Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType<PlayerStats>();
            return instance;
        }
    }
    #endregion

    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    [SerializeField] private float maxTotalHealth;

    public float Health => health;
    public float MaxHealth => maxHealth;
    public float MaxTotalHealth => maxTotalHealth;

    public void Start()
    {
        moduleObject = m_ModuleManager.GetModuleWithName("Dash");
        module = moduleObject as DashModule;

        m_PlayerController = GetComponent<GroundedCharacterController>();
        if (m_PlayerSprite == null)
            m_PlayerSprite = GetComponentInChildren<SpriteRenderer>();
    }

    public void Heal(float health)
    {
        Instantiate(HealParticle, gameObject.transform.position, transform.rotation);

        this.health += health;
        ClampHealth();

    }

    public void TakeDamage(float dmg, Vector2 hitDirection = default)
    {
        if (m_IsInvulnerable || m_ControlsLocked) return;

        // If dashing, ignore damage
        if (module != null && module.m_IsDashing)
            return;

        health -= dmg;
        ClampHealth();

        if (health > 0)
        {
            // trigger knockback + invulnerability
            ThrowBack(hitDirection);
        }
        else
        {
            // TODO: handle death
        }
    }

    public void AddHealth()
    {
        if (maxHealth < maxTotalHealth)
        {
            maxHealth += 1; health = maxHealth;
            if (onHealthChangedCallback != null)
                onHealthChangedCallback.Invoke();
        }

        Instantiate(AddHeartParticle, gameObject.transform.position, transform.rotation);
    }


    void ClampHealth()
    {
        health = Mathf.Clamp(health, 0, maxHealth);
        onHealthChangedCallback?.Invoke();
    }

    /// <summary>
    /// Throws the player back in the opposite direction of the hit,
    /// spawns hurt particle, starts invulnerability, and locks control briefly.
    /// </summary>
    public void ThrowBack(Vector2 hitDirection)
    {
        if (m_PlayerController == null) return;

        // Normalize direction; if zero, push backward by default
        if (hitDirection == Vector2.zero)
            hitDirection = Vector2.left;

        Vector2 knockDir = (-hitDirection.normalized + Vector2.up * 0.4f).normalized;
        Vector2 knockVelocity = knockDir * m_KnockbackForce;

        // Launch character (like a short air knockback)
        

        if (module.m_IsDashing)
        {
            module.InterruptDash(knockVelocity);
            //playerController.LaunchCharacter(bounceVelocity, true);
        }
        else
        {
            // fallback: set collider velocity directly
            m_PlayerController.LaunchCharacter(knockVelocity, true);

            m_ControlledCollider.UpdateWithVelocity(knockVelocity);
        }

        // Spawn hurt effect
        if (m_HurtEffectPrefab != null)
        {
            var effect = Instantiate(m_HurtEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect.gameObject, 2f);
        }

        // Start lockout and invulnerability
        StartCoroutine(InvulnerabilityRoutine());
        StartCoroutine(ControlLockoutRoutine());
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        m_IsInvulnerable = true;
        float elapsed = 0f;
        float flashInterval = 0.1f;
        bool visible = true;

        while (elapsed < m_InvulnerabilityDuration)
        {
            elapsed += flashInterval;
            visible = !visible;

            if (m_PlayerSprite != null)
                m_PlayerSprite.enabled = visible;

            yield return new WaitForSeconds(flashInterval);
        }

        // End invulnerability and ensure sprite visible
        if (m_PlayerSprite != null)
            m_PlayerSprite.enabled = true;

        m_IsInvulnerable = false;
    }

    private IEnumerator ControlLockoutRoutine()
    {
        m_ControlsLocked = true;

        if (m_PlayerController != null)
            m_PlayerController.SetInputEnabled(false);

        yield return new WaitForSeconds(m_ControlLockoutDuration);

        if (m_PlayerController != null)
            m_PlayerController.SetInputEnabled(true);

        m_ControlsLocked = false;
    }
}

