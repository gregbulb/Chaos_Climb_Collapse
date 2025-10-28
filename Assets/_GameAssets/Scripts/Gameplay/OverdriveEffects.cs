using UnityEngine;

public class OverdriveEffects : MonoBehaviour
{
    [SerializeField] private HypeMeter hypeMeter;
    [SerializeField] private ParticleSystem overdriveParticles;
    [SerializeField] private GameObject overdrivetext;


    private void OnEnable()
    {
        hypeMeter.OnOverdriveStart += ActivateOverdriveEffects;
        hypeMeter.OnOverdriveEnd += DeactivateOverdriveEffects;
    }

    private void OnDisable()
    {
        hypeMeter.OnOverdriveStart -= ActivateOverdriveEffects;
        hypeMeter.OnOverdriveEnd -= DeactivateOverdriveEffects;
    }

    private void ActivateOverdriveEffects()
    {
        Debug.Log("Overdrive started! Activate glow, music, etc.");
        if (overdriveParticles != null)
            overdriveParticles.Play();

        if (overdrivetext != null)
            overdrivetext.SetActive(true);

        // You could also:
        // - Change camera color
        // - Increase game speed
        // - Trigger screen shake
    }

    private void DeactivateOverdriveEffects()
    {
        Debug.Log("Overdrive ended!");
        if (overdriveParticles != null)
            overdriveParticles.Stop();

        if (overdrivetext != null)
            overdrivetext.SetActive(false);
    }
}
