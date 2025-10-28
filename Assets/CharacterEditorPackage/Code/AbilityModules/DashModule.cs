using UnityEngine;
using System.Collections;

public class DashModule : GroundedControllerAbilityModule, IHypeReactiveAbility
{
    [Header("Dash Settings")]
    [SerializeField] private float m_DashDistance = 8f;
    [SerializeField] private float m_DashDuration = 0.12f;
    [SerializeField] private float m_DashCooldown = 1f;
    [SerializeField] private bool m_OverridePreviousSpeed = true;

    [Header("Dash Limits")]
    [SerializeField] private int m_MaxAirDashes = 1;

    [Header("Dash Reset Conditions")]
    [Tooltip("Layers that will reset dash when touched while airborne")]
    [SerializeField] private LayerMask m_DashResetLayers;
    [SerializeField] private bool m_ResetOnGrounded = true;
    [SerializeField] private float m_ResetCheckRadius = 0.6f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem m_DashBurstEffectPrefab;
    [SerializeField] private ParticleSystem m_DashTrailEffectPrefab;
    [SerializeField] private GameObject m_HitImpactPrefab;

    [Header("Aim / Input")]
    [SerializeField] private GameObject m_AimArrowPrefab;
    [SerializeField] private bool m_SlowTimeDuringAim = true;
    [Range(0.01f, 1f)] [SerializeField] private float m_AimTimeScale = 0.25f;

    [Header("Enemy Attack / Lock")]
    [SerializeField] private LayerMask m_EnemyLayer;
    [SerializeField] private GameObject m_LockIndicatorPrefab;
    [SerializeField] private float m_HitboxRadius = 0.6f;
    [SerializeField] private float m_HitDamage = 5f;
    [SerializeField] private float m_BounceSpeed = 12f;

    [Header("Hype Modifiers")]
    [SerializeField] private float m_OverdriveDistanceMultiplier = 1.4f;
    [SerializeField] private float m_OverdriveDurationMultiplier = 0.9f;
    [SerializeField] private float m_CollapseDistanceMultiplier = 0.7f;
    [SerializeField] private float m_CollapseDurationMultiplier = 1.3f;

    private float m_LastDashTime = -999f;
    [HideInInspector] public bool m_IsDashing = false;
    private int m_CurrentDashCount = 0;
    private Coroutine m_ActiveDashCoroutine = null;

    // Touch + reset state
    private bool m_IsTouchingResetSurface = false;
    private bool m_WasTouchingResetSurface = false;
    private float m_LastWallTouchTime = -999f;
    private const float m_WallTouchGrace = 0.15f;

    // Aim state
    private bool m_IsAiming = false;
    private GameObject m_AimArrowInstance;
    private Camera m_Camera;
    private float m_OriginalTimeScale;
    private float m_OriginalFixedDeltaTime;

    // Effects + damage
    private ParticleSystem m_DashTrailInstance;
    private Transform m_LockedEnemyTransform;
    private GameObject m_LockInstance;
    private DamageHitbox m_HitboxInstance;

    private GameObject DashIndicator;

    // Base stats for hype
    private float m_BaseDashDistance;
    private float m_BaseDashDuration;
    private float m_EnemyRayCastDistance;

    protected override void ResetState()
    {
        base.ResetState();
        m_LastDashTime = -m_DashCooldown;
        m_IsDashing = false;
        m_CurrentDashCount = 0;
        m_IsTouchingResetSurface = false;
        m_WasTouchingResetSurface = false;
        m_LockedEnemyTransform = null;
        m_LockInstance = null;
        m_HitboxInstance = null;

        m_BaseDashDistance = m_DashDistance;
        m_BaseDashDuration = m_DashDuration;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }

    private void Awake()
    {
        m_Camera = Camera.main;
        m_OriginalTimeScale = Time.timeScale;
        m_OriginalFixedDeltaTime = Time.fixedDeltaTime;
        m_BaseDashDistance = m_DashDistance;
        m_BaseDashDuration = m_DashDuration;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }

    public void Start()
    {
        DashIndicator = GameManager.Instance.DashIndicator;
    }



    // --- AIM / INPUT ---
    private void BeginAim()
    {
        if (m_IsDashing) return;
        m_IsAiming = true;

        if (m_AimArrowPrefab && !m_AimArrowInstance)
        {
            Vector3 pos = m_ControlledCollider.GetCapsuleTransform().GetPosition();
            m_AimArrowInstance = Instantiate(m_AimArrowPrefab, pos, Quaternion.identity, m_ControlledCollider.transform);
        }

        if (m_SlowTimeDuringAim)
        {
            Time.timeScale = m_AimTimeScale;
            Time.fixedDeltaTime = m_OriginalFixedDeltaTime * m_AimTimeScale;
        }
    }

    private void EndAimCleanup()
    {
        m_IsAiming = false;
        if (m_AimArrowInstance) Destroy(m_AimArrowInstance);
        ClearLock();

        if (m_SlowTimeDuringAim)
        {
            Time.timeScale = m_OriginalTimeScale;
            Time.fixedDeltaTime = m_OriginalFixedDeltaTime;
        }
    }

    // --- DASH START ---
    private void BeginDash(Vector2 dashDirection)
    {
        if (m_IsDashing) return;

        m_LastDashTime = Time.fixedTime;
        m_IsDashing = true;

        if (!m_ControlledCollider.IsGrounded())
            m_CurrentDashCount++;

        EndAimCleanup();

        if (m_DashBurstEffectPrefab)
        {
            var burst = Instantiate(m_DashBurstEffectPrefab, m_ControlledCollider.GetCapsuleTransform().GetPosition(), Quaternion.identity);
            burst.Play();
            Destroy(burst.gameObject, 1f);
        }

        if (m_DashTrailEffectPrefab)
        {
            m_DashTrailInstance = Instantiate(m_DashTrailEffectPrefab, m_ControlledCollider.GetCapsuleTransform().GetPosition(), Quaternion.identity, m_ControlledCollider.transform);
            m_DashTrailInstance.Play();
        }

        CreateHitbox();
        if (m_ActiveDashCoroutine != null) StopCoroutine(m_ActiveDashCoroutine);
        m_ActiveDashCoroutine = StartCoroutine(DashRoutine(dashDirection));
    }

    private IEnumerator DashRoutine(Vector2 dashDir)
    {
        float requiredSpeed = m_DashDistance / Mathf.Max(0.0001f, m_DashDuration);
        Vector2 dashVelocity = dashDir.normalized * requiredSpeed;
        Vector2 prevVel = m_ControlledCollider.GetVelocity();

        float elapsed = 0f;
        while (elapsed < m_DashDuration)
        {
            elapsed += Time.fixedDeltaTime;
            Vector2 applyVel = m_OverridePreviousSpeed ? dashVelocity : new Vector2(dashVelocity.x, prevVel.y);
            m_ControlledCollider.UpdateWithVelocity(applyVel);
            yield return new WaitForFixedUpdate();
        }

        if (m_DashTrailInstance)
        {
            m_DashTrailInstance.Stop();
            Destroy(m_DashTrailInstance.gameObject, 1f);
        }

        DestroyHitbox();

        if (m_OverridePreviousSpeed)
            m_ControlledCollider.UpdateWithVelocity(Vector2.zero);
        else
            m_ControlledCollider.UpdateWithVelocity(prevVel);

        m_IsDashing = false;
        m_ActiveDashCoroutine = null;
        DashIndicator.SetActive(false);
    }

    // --- DAMAGE + ENEMY HIT ---
    public void OnHitEnemy(BaseEnemy enemy, Vector3 contactPoint)
    {
        if (enemy == null) return;
        enemy.TakeDamage(m_HitDamage, Vector2.zero, 0.05f);
        if (m_HitImpactPrefab) Instantiate(m_HitImpactPrefab, contactPoint, Quaternion.identity);

        Vector2 bounceVel = new Vector2(0f, Mathf.Abs(m_BounceSpeed));
        InterruptDash(bounceVel);


        m_CurrentDashCount = 0;
        m_LastDashTime = Time.fixedTime - m_DashCooldown;
        Instantiate(GameManager.Instance.DashIReadyFX, m_ControlledCollider.GetCapsuleTransform().GetPosition(), transform.rotation);
        ClearLock();
    }

    // --- HITBOX CREATION ---
    private void CreateHitbox()
    {
        GameObject go = new GameObject("DashHitbox");
        go.layer = 31;
        go.transform.SetParent(m_ControlledCollider.transform, false);
        var dh = go.AddComponent<DamageHitbox>();
        dh.Owner = this;
        dh.Radius = m_HitboxRadius;
        dh.EnemyLayer = m_EnemyLayer;
        m_HitboxInstance = dh;
    }

    private void DestroyHitbox()
    {
        if (m_HitboxInstance)
        {
            Destroy(m_HitboxInstance.gameObject);
            m_HitboxInstance = null;
        }
    }

    // --- DASH INTERRUPT ---
    public void InterruptDash(Vector2 overrideVelocity)
    {
        if (!m_IsDashing) return;
        if (m_ActiveDashCoroutine != null)
            StopCoroutine(m_ActiveDashCoroutine);
        DestroyHitbox();
        m_IsDashing = false;
        m_ActiveDashCoroutine = null;
        m_ControlledCollider.UpdateWithVelocity(overrideVelocity);
    }

    // --- PHYSICS + RESET ---
    public void FixedUpdate()
    {
        if (m_ControlledCollider.IsGrounded() && m_ResetOnGrounded)
        {
            m_CurrentDashCount = 0;
            return;
        }

        Vector3 checkCenter = m_ControlledCollider.GetCapsuleTransform().GetPosition();
        Collider[] hits = Physics.OverlapSphere(checkCenter, m_ResetCheckRadius, m_DashResetLayers, QueryTriggerInteraction.Collide);
        m_IsTouchingResetSurface = (hits != null && hits.Length > 0);

        if (m_IsTouchingResetSurface && !m_WasTouchingResetSurface)
        {
            m_CurrentDashCount = 0;
            m_LastWallTouchTime = Time.fixedTime;
        }

        if (Time.fixedTime - m_LastWallTouchTime <= m_WallTouchGrace)
            m_CurrentDashCount = 0;

        m_WasTouchingResetSurface = m_IsTouchingResetSurface;

    }

    public void LateUpdate()
    {
        if(CanStartDash())
        {
            if(!DashIndicator.activeInHierarchy)
            {
                DashIndicator.SetActive(true);
                Instantiate(GameManager.Instance.DashIReadyFX, m_ControlledCollider.GetCapsuleTransform().GetPosition(), transform.rotation);
            }
        }
    }

    public override void InactiveUpdateModule()
    {
        // Clear transient states only
        if (!m_ControlledCollider.IsGrounded())
        {
            m_IsTouchingResetSurface = false;
            m_WasTouchingResetSurface = false;
        }
    }

    // --- INPUT ---
    private void Update()
    {
        if (!m_IsAiming)
        {
            if (Input.GetMouseButtonDown(0) && CanStartDash())
                BeginAim();
            return;
        }

        UpdateAimRotation();
        UpdateLockDetection();

        if (Input.GetMouseButtonUp(0))
        {
            Vector2 aimDir = GetAimDirection();
            if (aimDir.sqrMagnitude < 0.0001f) aimDir = Vector2.right;
            BeginDash(aimDir);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            EndAimCleanup();
    }

    private void UpdateLockDetection()
    {
        m_LockedEnemyTransform = null;
        Vector2 start = m_ControlledCollider.GetCapsuleTransform().GetPosition();
        Vector2 dir = GetAimDirection();
        if (dir.sqrMagnitude < 0.0001f) return;

        
        if (Physics.Raycast(start, dir, out RaycastHit hit, m_EnemyRayCastDistance, m_EnemyLayer, QueryTriggerInteraction.Collide))
        {
            var enemy = hit.collider.GetComponentInParent<Transform>();
            if (enemy != null)
            {
                m_LockedEnemyTransform = enemy;
                ShowLockOn(enemy);
                return;
            }
        }

        ClearLock();
    }

    private void ShowLockOn(Transform enemy)
    {
        if (!m_LockIndicatorPrefab) return;
        if (m_LockedEnemyTransform == enemy && m_LockInstance) return;

        ClearLock();
        m_LockedEnemyTransform = enemy;
        m_LockInstance = Instantiate(m_LockIndicatorPrefab);
        var li = m_LockInstance.GetComponent<LockIndicator>();
        if (li) li.SetTarget(m_LockedEnemyTransform);
        else
        {
            m_LockInstance.transform.SetParent(m_LockedEnemyTransform, true);
            m_LockInstance.transform.localPosition = Vector3.up * 0.1f;
        }
    }

    private void ClearLock()
    {
        m_LockedEnemyTransform = null;
        if (m_LockInstance) Destroy(m_LockInstance);
        m_LockInstance = null;
    }

    private Vector2 GetAimDirection()
    {
        if (!m_Camera) m_Camera = Camera.main;
        Vector3 playerPos = m_ControlledCollider.GetCapsuleTransform().GetPosition();
        Vector3 mouseScreen = Input.mousePosition;
        Vector3 mouseWorld = m_Camera.ScreenToWorldPoint(new Vector3(mouseScreen.x, mouseScreen.y, m_Camera.WorldToScreenPoint(playerPos).z));
        return (mouseWorld - playerPos).normalized;
    }

    private void UpdateAimRotation()
    {
        if (!m_AimArrowInstance) return;
        Vector3 pos = m_ControlledCollider.GetCapsuleTransform().GetPosition();
        m_AimArrowInstance.transform.position = pos;
        Vector2 dir = GetAimDirection();
        if (dir.sqrMagnitude < 0.0001f) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        m_AimArrowInstance.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public bool CanStartDash()
    {
        bool cooldownReady = (Time.fixedTime - m_LastDashTime >= m_DashCooldown);
        bool grounded = m_ControlledCollider.IsGrounded();
        bool hasAirDash = m_CurrentDashCount < m_MaxAirDashes;
        return cooldownReady && !m_IsDashing && !m_IsAiming && (grounded || hasAirDash);
    }

    // --- IHypeReactiveAbility ---
    public void OnOverdriveStart()
    {
        m_DashDistance = m_BaseDashDistance * m_OverdriveDistanceMultiplier;
        m_DashDuration = m_BaseDashDuration * m_OverdriveDurationMultiplier;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }

    public void OnOverdriveEnd()
    {
        m_DashDistance = m_BaseDashDistance;
        m_DashDuration = m_BaseDashDuration;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }

    public void OnCollapse()
    {
        m_DashDistance = m_BaseDashDistance * m_CollapseDistanceMultiplier;
        m_DashDuration = m_BaseDashDuration * m_CollapseDurationMultiplier;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }

    public void OnRecoverFromCollapse()
    {
        m_DashDistance = m_BaseDashDistance;
        m_DashDuration = m_BaseDashDuration;
        m_EnemyRayCastDistance = (m_DashDistance * 2) + 2;
    }
}


