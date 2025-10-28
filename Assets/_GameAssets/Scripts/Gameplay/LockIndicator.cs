using UnityEngine;

public class LockIndicator : MonoBehaviour
{
    [Tooltip("Offset in world space from target's position")]
    public Vector3 offset = Vector3.up * 0.5f;

    Transform _target;

    public void SetTarget(Transform t)
    {
        _target = t;
        gameObject.SetActive(t != null);
    }

    void Update()
    {
        if (_target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = _target.position + offset;
        // optionally face the camera / rotate for effect
        transform.rotation = Quaternion.identity;
    }
}
