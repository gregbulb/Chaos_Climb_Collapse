using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// ScoreAndComboManager
/// - Tracks airborne time (ignores wall-contact or grounded)
/// - Awards points periodically while airborne (configurable)
/// - Tracks kill-chains (multi kill within chainWindowSeconds)
/// - Spawns UI popups and point FX, updates total score UI
/// - Enemies should call RegisterKill(position) when they die
/// </summary>
public class ScoreAndComboManager : MonoBehaviour
{
    public static ScoreAndComboManager Instance { get; private set; }

    [Header("Player / Detection")]
    [Tooltip("Reference to player's GroundedCharacterController (used to read grounded/wall-touch state).")]
    [SerializeField] private GroundedCharacterController playerController;
    private ControlledCapsuleCollider m_ControlledCollider;

    [Header("Airtime Scoring")]
    [Tooltip("Number of seconds of continuous airborne time required to award an airtime tick.")]
    [SerializeField] private float secondsPerAirtimeTick = 1f;
    [Tooltip("Points awarded per airtime tick.")]
    [SerializeField] private int pointsPerAirtimeTick = 10;
    [Tooltip("Delay before airtime ticks start counting (prevents quick jumps from awarding points).")]
    [SerializeField] private float airtimeStartDelay = 1.5f;  // <-- NEW
    [Tooltip("Show a progress fill for the airtime tick.")]
    [SerializeField] private Image airtimeFillImage; // set Image type = Filled in inspector
    [Tooltip("Text for small '+points' popup when airtime tick awarded.")]
    [SerializeField] private GameObject pointPopupPrefab;
    [Tooltip("Sound played on awarding points.")]
    [SerializeField] private AudioClip pointCollectSound;

    [Header("Kill Chain (Multi-kill)")]
    [Tooltip("Time window for chaining kills (seconds).")]
    [SerializeField] private float chainWindowSeconds = 2.0f;
    [Tooltip("Base points for a single kill.")]
    [SerializeField] private int baseKillPoints = 20;
    [Tooltip("Additional multiplier applied per chain step (1.0 means no scaling).")]
    [SerializeField] private float chainMultiplierPerKill = 0.5f; // chain of 2 => multiplier 1 + 0.5 = 1.5
    [Tooltip("UI text to show chain messages (world-space or screen-space).")]
    [SerializeField] private TextMeshProUGUI killChainText;
    [Tooltip("Lifetime of the chain popup UI.")]
    [SerializeField] private float killChainPopupDuration = 1.6f;

    [Header("Score UI")]
    [SerializeField] private TextMeshProUGUI pointsText;

    [Header("FX")]
    [SerializeField] private GameObject pointFXPrefab; // spawn at enemy when giving points

    // internal state
    private float currentAirborneSeconds = 0f;
    private float airtimeTickAccumulator = 0f;

    private int totalPoints = 0;

    // chain state
    private int chainCount = 0;
    private float lastKillTime = -999f;
    private Coroutine killChainCoroutine = null;

    // audio
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        Instance = this;

        if (playerController == null)
        {
            Debug.LogWarning("[ScoreAndComboManager] PlayerController is not assigned. Trying to auto-find.");
            var player = FindObjectOfType<GroundedCharacterController>();
            if (player != null) playerController = player;
            m_ControlledCollider = player.GetCollider() as ControlledCapsuleCollider;
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        UpdatePointsUI();
        UpdateAirtimeUI(0f);
        if (killChainText) killChainText.text = "";
    }

    private void Update()
    {
        // 1) Airborne detection: count only if player is not grounded AND not touching a wall/net.
        // We'll use playerController.GetLastTouchingSurfaceTime() as a proxy for recent wall touch.
        // If the player is grounded -> reset counters.
        if (playerController == null)
            return;

        bool grounded = playerController.GetCollider().IsGrounded();

        // consider touching surface if they touched side recently (wall cling)
        float lastTouch = playerController.GetLastTouchingSurfaceTime();
        float timeSinceTouch = Time.time - lastTouch;
        bool recentlyTouchedSurface = (Time.time - lastTouch) <= 0.12f; // small grace (tweak if needed)

        // Airborne is true only when not grounded and not recently touching side surfaces
        bool isAirborne = !grounded && !recentlyTouchedSurface;

        if (isAirborne)
        {
            currentAirborneSeconds += Time.deltaTime;

            // Only start ticking after delay has passed
            if (currentAirborneSeconds >= airtimeStartDelay)
            {
                airtimeTickAccumulator += Time.deltaTime;

                // update fill UI (progress toward next tick)
                float fill = Mathf.Clamp01(airtimeTickAccumulator / Mathf.Max(0.0001f, secondsPerAirtimeTick));
                UpdateAirtimeUI(fill);

                if (airtimeTickAccumulator >= secondsPerAirtimeTick)
                {
                    // award points, spawn popup at player
                    AwardAirtimePoints();
                    airtimeTickAccumulator -= secondsPerAirtimeTick; // allow accumulation leftover
                    UpdateAirtimeUI(airtimeTickAccumulator / secondsPerAirtimeTick);
                }
            }
            else
            {
                // show progress toward delay if you want, or just keep UI empty
                UpdateAirtimeUI(currentAirborneSeconds / airtimeStartDelay);
            }
        }
        else
        {
            // reset airborne counters (but do not zero totalPoints)
            currentAirborneSeconds = 0f;
            airtimeTickAccumulator = 0f;
            UpdateAirtimeUI(0f);
        }
    }

    private void AwardAirtimePoints()
    {
        totalPoints += pointsPerAirtimeTick;
        UpdatePointsUI();

        // spawn popup near player
        if (pointPopupPrefab != null && playerController != null)
        {
            Vector3 spawn = m_ControlledCollider.GetCapsuleTransform().GetPosition() + Vector3.up * 0.6f;
            var popup = Instantiate(pointPopupPrefab, spawn, Quaternion.identity);
            // try to set a text component if present (optional)
            var tmp = popup.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null)
                tmp.text = "+" + pointsPerAirtimeTick.ToString();
            Destroy(popup, 1.2f);
        }

        if (pointFXPrefab != null && playerController != null)
        {
            Instantiate(pointFXPrefab, m_ControlledCollider.GetCapsuleTransform().GetPosition(), Quaternion.identity);
        }

        if (pointCollectSound != null)
            audioSource.PlayOneShot(pointCollectSound);
    }

    private void UpdateAirtimeUI(float fill)
    {
        if (airtimeFillImage)
            airtimeFillImage.fillAmount = fill;
    }

    private void UpdatePointsUI()
    {
        if (pointsText)
            pointsText.text = totalPoints.ToString();
    }

    /// <summary>
    /// Call this when an enemy dies to register a kill and award chain points.
    /// Enemies should call: ScoreAndComboManager.Instance.RegisterKill(enemy.transform.position);
    /// </summary>
    public void RegisterKill(Vector3 enemyPosition)
    {
        float now = Time.time;

        // chain logic: if within chainWindowSeconds, continue chain
        if (now - lastKillTime <= chainWindowSeconds)
        {
            chainCount++;
        }
        else
        {
            chainCount = 1;
        }

        lastKillTime = now;

        // compute points for this kill: baseKillPoints * (1 + (chainCount-1)*chainMultiplierPerKill)
        float multiplier = 1f + (chainCount - 1) * chainMultiplierPerKill;
        int pointsAwarded = Mathf.RoundToInt(baseKillPoints * multiplier);
        totalPoints += pointsAwarded;
        UpdatePointsUI();

        // spawn point popup at enemy position
        if (pointPopupPrefab != null)
        {
            var popup = Instantiate(pointPopupPrefab, enemyPosition + Vector3.up * 0.3f, Quaternion.identity);
            var tmp = popup.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null)
                tmp.text = "+" + pointsAwarded.ToString();
            Destroy(popup, 1.6f);
        }

        // spawn FX at enemy
        if (pointFXPrefab != null)
        {
            Instantiate(pointFXPrefab, enemyPosition, Quaternion.identity);
        }

        // play sound
        if (pointCollectSound != null)
            audioSource.PlayOneShot(pointCollectSound);

        // show chain UI
        if (killChainCoroutine != null) StopCoroutine(killChainCoroutine);
        killChainCoroutine = StartCoroutine(ShowKillChainPopup(chainCount, pointsAwarded));
    }

    private IEnumerator ShowKillChainPopup(int chain, int points)
    {
        if (killChainText == null) yield break;

        if (chain <= 1)
        {
            killChainText.text = "Kill +" + points;
        }
        else
        {
            killChainText.text = chain + "x Chain! +" + points;
        }

        // simple fade-out by alpha (if text has color)
        Color orig = killChainText.color;
        float t = 0f;
        while (t < killChainPopupDuration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(1f, 0f, t / killChainPopupDuration);
            killChainText.color = new Color(orig.r, orig.g, orig.b, a);
            yield return null;
        }

        killChainText.color = orig;
        killChainText.text = "";
    }

    // External helpers
    public int GetTotalPoints() => totalPoints;

    // Optional: reset score
    public void ResetScore()
    {
        totalPoints = 0;
        UpdatePointsUI();
        chainCount = 0;
        lastKillTime = -999f;
    }
}
