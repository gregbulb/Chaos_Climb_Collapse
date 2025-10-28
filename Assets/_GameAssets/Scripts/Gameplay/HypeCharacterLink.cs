using UnityEngine;

[RequireComponent(typeof(HypeMeter))]
[RequireComponent(typeof(GroundedCharacterController))]
public class HypeCharacterLink : MonoBehaviour
{
    [Header("Hype References")]
    [SerializeField] private HypeMeter hypeMeter;
    [SerializeField] private GroundedCharacterController playerController;
    [SerializeField] private AbilityModuleManager abilityManager; // ?? Add this to access modules

    [Header("Overdrive Modifiers")]
    [SerializeField] private float overdriveWalkForceMultiplier = 1.5f;
    [SerializeField] private float overdriveJumpVelocityMultiplier = 1.3f;
    [SerializeField] private float overdriveGravityMultiplier = 0.8f;
    [SerializeField] private float overdriveAirControlMultiplier = 0.8f;
    [SerializeField] private Color overdriveTint = Color.yellow;

    [Header("Collapse Modifiers")]
    [SerializeField] private float collapseWalkForceMultiplier = 0.5f;
    [SerializeField] private float collapseJumpVelocityMultiplier = 0.5f;
    [SerializeField] private float collapseGravityMultiplier = 1.2f;
    [SerializeField] private float collapseAirControlMultiplier = 1.2f;
    [SerializeField] private Color collapseTint = Color.gray;

    private SpriteRenderer spriteRenderer;

    // Store base stats so we can restore them
    private float baseWalkForce;
    private float baseJumpVelocity;
    private float baseGravity;
    private float baseAirControl;

    private void Awake()
    {
        if (!hypeMeter) hypeMeter = GetComponent<HypeMeter>();
        if (!playerController) playerController = GetComponent<GroundedCharacterController>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // Cache baseline values
        baseWalkForce = playerController.GetWalkForce();
        baseJumpVelocity = playerController.GetJumpVelocity();
        baseGravity = playerController.GetGravity().magnitude;
        baseAirControl = playerController.GetAirControl();
    }

    private void OnEnable()
    {
        hypeMeter.OnOverdriveStart += ApplyOverdriveMode;
        hypeMeter.OnOverdriveEnd += RestoreNormalMode;
        hypeMeter.OnCollapse += ApplyCollapseMode;
        hypeMeter.OnRecoverFromCollapse += RestoreNormalMode;
    }

    private void OnDisable()
    {
        hypeMeter.OnOverdriveStart -= ApplyOverdriveMode;
        hypeMeter.OnOverdriveEnd -= RestoreNormalMode;
        hypeMeter.OnCollapse -= ApplyCollapseMode;
        hypeMeter.OnRecoverFromCollapse -= RestoreNormalMode;
    }

    private void ApplyOverdriveMode()
    {
        playerController.OverrideStats(
            baseWalkForce * overdriveWalkForceMultiplier,
            baseJumpVelocity * overdriveJumpVelocityMultiplier,
            baseGravity * overdriveGravityMultiplier, 
            baseAirControl * overdriveAirControlMultiplier
        );
        if (spriteRenderer != null)
            spriteRenderer.color = overdriveTint;

        // ?? Broadcast to modules
        BroadcastToModules(m => m.OnOverdriveStart());
    }

    private void ApplyCollapseMode()
    {
        playerController.OverrideStats(
            baseWalkForce * collapseWalkForceMultiplier,
            baseJumpVelocity * collapseJumpVelocityMultiplier,
            baseGravity * collapseGravityMultiplier,
            baseAirControl * collapseAirControlMultiplier
        );
        if (spriteRenderer != null)
            spriteRenderer.color = collapseTint;

        BroadcastToModules(m => m.OnCollapse());
    }

    private void RestoreNormalMode()
    {
        playerController.OverrideStats(baseWalkForce, baseJumpVelocity, baseGravity, baseAirControl);
        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        BroadcastToModules(m => m.OnOverdriveEnd());
        BroadcastToModules(m => m.OnRecoverFromCollapse());
    }

    // --- Broadcast helper ---
    private void BroadcastToModules(System.Action<IHypeReactiveAbility> action)
    {
        if (abilityManager == null) return;

        foreach (var module in abilityManager.GetComponentsInChildren<AbilityModule>())
        {
            if (module is IHypeReactiveAbility hypeReactive)
                action.Invoke(hypeReactive);
        }
    }
}
