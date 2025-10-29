using UnityEngine;
using System.Collections;

public class CameraFlipEffect : MonoBehaviour
{
    [Header("Settings")]
    public float flipDuration = 5f; // How long to stay flipped
    public bool useSmoothFlip = true;
    public float flipSpeed = 5f; // Speed of rotation if smooth

    private bool isFlipped = false;
    private Coroutine flipRoutine;

    public void TriggerFlip()
    {
        if (flipRoutine != null)
            StopCoroutine(flipRoutine);
        flipRoutine = StartCoroutine(FlipCoroutine());
    }

    private IEnumerator FlipCoroutine()
    {
        float targetAngle = isFlipped ? 0f : 180f;
        float startAngle = transform.localEulerAngles.z;
        float elapsed = 0f;

        isFlipped = !isFlipped;

        if (useSmoothFlip)
        {
            while (elapsed < flipSpeed)
            {
                elapsed += Time.deltaTime * flipSpeed;
                float angle = Mathf.LerpAngle(startAngle, targetAngle, elapsed / flipSpeed);
                transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, angle);
                yield return null;
            }
        }
        else
        {
            transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, targetAngle);
        }

        // Stay flipped for duration
        yield return new WaitForSeconds(flipDuration);

        // Return to normal
        startAngle = transform.localEulerAngles.z;
        elapsed = 0f;

        if (useSmoothFlip)
        {
            while (elapsed < flipSpeed)
            {
                elapsed += Time.deltaTime * flipSpeed;
                float angle = Mathf.LerpAngle(startAngle, 0f, elapsed / flipSpeed);
                transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, angle);
                yield return null;
            }
        }
        else
        {
            transform.localRotation = Quaternion.Euler(transform.localEulerAngles.x, transform.localEulerAngles.y, 0f);
        }

        isFlipped = false;
        flipRoutine = null;
    }
}
