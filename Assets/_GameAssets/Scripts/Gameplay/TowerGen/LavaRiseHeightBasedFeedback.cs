using UnityEngine;

public class LavaRiseHeightBasedFeedback : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public AudioSource lavaAudio;       // Lava rumble or bubbling sound
    public Transform cameraTransform;   // Reference to player's camera for shake effect

    [Header("Speed Settings")]
    public float baseSpeed = 1f;
    public float maxExtraSpeed = 5f;
    public float catchUpDistance = 30f;
    public float safeDistance = 5f;
    public float smoothing = 2f;
    public float distanceToPlayer;

    [Header("Feedback Settings")]
    public float maxShakeIntensity = 0.3f;
    public float maxAudioVolume = 1f;
    public float minAudioVolume = 0.2f;
    public float shakeSmoothing = 10f;

    private float targetSpeed;
    private float currentSpeed;
    private Vector3 originalCamPos;
    private float currentShake;

    void Start()
    {
        currentSpeed = baseSpeed;
        if (cameraTransform != null)
            originalCamPos = cameraTransform.localPosition;
    }

    void Update()
    {
        if (player == null)
            return;

        distanceToPlayer = player.position.y - transform.position.y;

        // --- LAVA SPEED LOGIC ---
        if (distanceToPlayer > catchUpDistance)
            targetSpeed = baseSpeed + maxExtraSpeed;
        else if (distanceToPlayer < safeDistance)
            targetSpeed = baseSpeed * 0.5f;
        else
        {
            float t = Mathf.InverseLerp(safeDistance, catchUpDistance, distanceToPlayer);
            targetSpeed = Mathf.Lerp(baseSpeed * 0.5f, baseSpeed + maxExtraSpeed, t);
        }

        currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * smoothing);
        transform.Translate(Vector3.up * currentSpeed * Time.deltaTime);

        // --- FEEDBACK LOGIC ---
        HandleAudio(distanceToPlayer);
        //HandleCameraShake(distanceToPlayer);
    }

    private void HandleAudio(float distance)
    {
        if (lavaAudio == null) return;

        // Closer = louder
        float proximity = Mathf.InverseLerp(catchUpDistance, safeDistance, distance);
        float targetVolume = Mathf.Lerp(minAudioVolume, maxAudioVolume, proximity);
        lavaAudio.volume = Mathf.Lerp(lavaAudio.volume, targetVolume, Time.deltaTime * 3f);
    }

    private void HandleCameraShake(float distance)
    {
        if (cameraTransform == null) return;

        // Closer = stronger shake
        float proximity = Mathf.InverseLerp(catchUpDistance, safeDistance, distance);
        float targetShake = Mathf.Lerp(0f, maxShakeIntensity, proximity);
        currentShake = Mathf.Lerp(currentShake, targetShake, Time.deltaTime * shakeSmoothing);

        Vector3 shakeOffset = new Vector3(
            Mathf.Sin(Time.time * 25f) * currentShake,
            Mathf.Cos(Time.time * 30f) * currentShake,
            0f
        );

        cameraTransform.localPosition = originalCamPos + shakeOffset;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit the lava!");
            // TODO: Trigger player death, restart, or burn animation
        }
    }

    private void OnDisable()
    {
        // Reset camera position when script stops
        if (cameraTransform != null)
            cameraTransform.localPosition = originalCamPos;
    }
}
