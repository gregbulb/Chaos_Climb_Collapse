using UnityEngine;
using UnityEngine.UI;
using System;

public class HypeMeter : MonoBehaviour
{
    [Header("Hype Settings")]
    [SerializeField] private float maxHype = 100f;
    [SerializeField] private float drainRate = 5f; // per second
    [SerializeField] private float likeRechargeAmount = 10f;
    [SerializeField] private float overdriveDuration = 5f;

    [Header("UI")]
    [SerializeField] private Image hypeBarFill; // assign in Inspector
    [SerializeField] private Color normalColor = Color.magenta;
    [SerializeField] private Color overdriveColor = Color.yellow;
    [SerializeField] private Color collapseColor = Color.gray;

    // Events other systems can subscribe to
    public Action OnOverdriveStart;
    public Action OnOverdriveEnd;
    public Action OnCollapse;
    public Action OnRecoverFromCollapse; // <<-- new

    private float currentHype;
    private bool isOverdrive;
    private bool isCollapsed;
    private float overdriveTimer;

    private void Start()
    {
        currentHype = maxHype * 0.5f; // start at half hype
        SetBarColor(normalColor);
        UpdateUI();
    }

    private void Update()
    {
        if (isOverdrive)
        {
            // During overdrive, countdown the timer but don't drain bar
            overdriveTimer -= Time.deltaTime;
            if (overdriveTimer <= 0f)
                EndOverdrive();
        }
        else
        {
            // Normal drain (only when not collapsed)
            if (!isCollapsed)
            {
                currentHype -= drainRate * Time.deltaTime;
                currentHype = Mathf.Clamp(currentHype, 0f, maxHype);
                UpdateUI();

                if (currentHype <= 0f && !isCollapsed)
                    Collapse();

                if (currentHype >= maxHype && !isOverdrive)
                    StartOverdrive();
            }
        }

        // Debug: test likes with L key
        if (Input.GetKeyDown(KeyCode.L))
            AddHype(likeRechargeAmount);
    }

    /// <summary>
    /// Add hype to the meter. If collapsed, recover. If this reaches max, immediately start overdrive.
    /// </summary>
    public void AddHype(float amount)
    {
        if (amount <= 0f) return;

        // If collapsed, recover first
        if (isCollapsed)
        {
            isCollapsed = false;
            SetBarColor(normalColor);
            OnRecoverFromCollapse?.Invoke();
            Debug.Log("?? Recovered from collapse!");
        }

        // If currently in overdrive, ignore adding (bar doesn't change)
        if (isOverdrive)
            return;

        currentHype += amount;
        currentHype = Mathf.Clamp(currentHype, 0f, maxHype);
        UpdateUI();

        // If we reached or exceeded max hype, immediately start overdrive
        if (currentHype >= maxHype && !isOverdrive)
        {
            StartOverdrive();
        }
    }

    private void Collapse()
    {
        isCollapsed = true;
        currentHype = 0f;
        UpdateUI();
        SetBarColor(collapseColor);
        OnCollapse?.Invoke();
        Debug.Log("?? Collapse! Player is losing hype!");
    }

    private void StartOverdrive()
    {
        isOverdrive = true;
        overdriveTimer = overdriveDuration;
        SetBarColor(overdriveColor);
        // keep bar visually full during overdrive
        currentHype = maxHype;
        UpdateUI();
        OnOverdriveStart?.Invoke();
        Debug.Log("?? HYPE OVERDRIVE!");
    }

    private void EndOverdrive()
    {
        isOverdrive = false;
        SetBarColor(normalColor);
        // reset bar to a sensible partial value after overdrive
        currentHype = maxHype * 0.5f;
        UpdateUI();
        OnOverdriveEnd?.Invoke();
        Debug.Log("? Overdrive ended.");
    }

    private void UpdateUI()
    {
        if (hypeBarFill != null)
            hypeBarFill.fillAmount = Mathf.Clamp01(currentHype / maxHype);
    }

    private void SetBarColor(Color c)
    {
        if (hypeBarFill != null)
            hypeBarFill.color = c;
    }

    // Expose some useful read-only properties for other scripts
    public bool IsOverdrive => isOverdrive;
    public bool IsCollapsed => isCollapsed;
    public float CurrentHype => currentHype;
    public float MaxHype => maxHype;
}

