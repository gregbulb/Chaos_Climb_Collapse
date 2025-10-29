using UnityEngine;
using System.Collections;

[RequireComponent(typeof(LavaRiseHeightBasedFeedback))]
public class LavaSpeedBoost : MonoBehaviour
{
    [Header("References")]
    public LavaRiseHeightBasedFeedback lavaScript;
    public Renderer lavaRenderer; // Optional: The lava’s material renderer

    [Header("Boost Settings")]
    public float speedMultiplier = 2f;   // How much faster lava rises
    public float boostDuration = 5f;     // How long the effect lasts

    [Header("Visual FX")]
    public Color heatWaveColor = new Color(1f, 0.4f, 0f); // Hot orange
    public float glowIntensityMultiplier = 2f;            // Multiply emission intensity
    public float colorLerpSpeed = 3f;                     // How fast it changes color

    private bool isBoosting = false;
    private Coroutine boostRoutine;
    private Color originalColor;
    private float originalGlowIntensity;

    void Start()
    {
        if (lavaScript == null)
            lavaScript = GetComponent<LavaRiseHeightBasedFeedback>();

        if (lavaRenderer != null)
        {
            originalColor = lavaRenderer.material.GetColor("_EmissionColor");
            originalGlowIntensity = originalColor.maxColorComponent;
        }
    }

    public void TriggerSpeedBoost()
    {
        if (lavaScript == null)
        {
            Debug.LogWarning("LavaSpeedBoost: Missing reference to LavaRiseHeightBasedFeedback!");
            return;
        }

        if (boostRoutine != null)
            StopCoroutine(boostRoutine);

        boostRoutine = StartCoroutine(BoostCoroutine());
    }

    private IEnumerator BoostCoroutine()
    {
        isBoosting = true;

        float originalBaseSpeed = lavaScript.baseSpeed;
        float originalMaxExtraSpeed = lavaScript.maxExtraSpeed;

        // Apply speed boost
        lavaScript.baseSpeed *= speedMultiplier;
        lavaScript.maxExtraSpeed *= speedMultiplier;

        // Start visual transition
        if (lavaRenderer != null)
            StartCoroutine(ChangeLavaColor(true));

        yield return new WaitForSeconds(boostDuration);

        // Reset speeds
        lavaScript.baseSpeed = originalBaseSpeed;
        lavaScript.maxExtraSpeed = originalMaxExtraSpeed;

        // Revert visuals
        if (lavaRenderer != null)
            StartCoroutine(ChangeLavaColor(false));

        isBoosting = false;
        boostRoutine = null;
    }

    private IEnumerator ChangeLavaColor(bool boosting)
    {
        Material mat = lavaRenderer.material;
        Color startColor = mat.GetColor("_EmissionColor");
        Color targetColor = boosting ? heatWaveColor * glowIntensityMultiplier : originalColor;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * colorLerpSpeed;
            Color newColor = Color.Lerp(startColor, targetColor, t);
            mat.SetColor("_EmissionColor", newColor);
            yield return null;
        }

        // Ensure correct final color
        mat.SetColor("_EmissionColor", targetColor);
    }
}
