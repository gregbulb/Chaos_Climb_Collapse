using UnityEngine;
using System.Collections;

public class CameraZRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float negativeZ = -15f;
    public float positiveZ = 15f;

    [Header("Durations & Speed")]
    public float holdDuration = 1f;     // For random snap
    public float swingDuration = 2f;    // Total swing time
    public float swingSpeed = 2f;       // How fast it swings between -Z and +Z

    [Header("Runtime Controls")]
    public bool doRandomTilt = false;
    public bool doSwing = false;

    private float initialZ;
    private Coroutine currentRoutine;

    void Start()
    {
        initialZ = transform.eulerAngles.z;
    }

    void Update()
    {
        if (doRandomTilt)
        {
            doRandomTilt = false;
            StartNewRoutine(RandomTiltRoutine());
        }

        if (doSwing)
        {
            doSwing = false;
            StartNewRoutine(SwingRoutine());
        }
    }

    void StartNewRoutine(IEnumerator routine)
    {
        if (currentRoutine != null)
            StopCoroutine(currentRoutine);

        currentRoutine = StartCoroutine(routine);
    }

    IEnumerator RandomTiltRoutine()
    {
        // Pick randomly between -Z and +Z
        float targetZ = (Random.value > 0.5f) ? positiveZ : negativeZ;
        SetZRotation(targetZ);

        // Hold it for the given duration
        yield return new WaitForSeconds(holdDuration);

        // Restore
        SetZRotation(initialZ);
        currentRoutine = null;
    }

    IEnumerator SwingRoutine()
    {
        float elapsed = 0f;
        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            float z = Mathf.Lerp(negativeZ, positiveZ, (Mathf.Sin(Time.time * swingSpeed) + 1f) / 2f);
            SetZRotation(z);
            yield return null;
        }

        // Restore
        SetZRotation(initialZ);
        currentRoutine = null;
    }

    void SetZRotation(float z)
    {
        Vector3 euler = transform.eulerAngles;
        euler.z = z;
        transform.eulerAngles = euler;
    }

    public void DoRandomTilt()
    {
        doRandomTilt = true;
    }

    public void DoSwing()
    {
        doSwing = true;
    }
}


