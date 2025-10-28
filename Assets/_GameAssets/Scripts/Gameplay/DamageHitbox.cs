using UnityEngine;
using System.Collections.Generic;

public class DamageHitbox : MonoBehaviour
{
    public DashModule Owner;
    public float Radius = 0.5f;
    public LayerMask EnemyLayer;
    public bool UseTrigger = true;

    // prevent multiple hits to same enemy in a single dash
    HashSet<int> _hitIds = new HashSet<int>();

    void Awake()
    {
        // ensure there's a trigger collider on this object
        SphereCollider sc = gameObject.AddComponent<SphereCollider>();
        sc.isTrigger = true;
        sc.radius = Radius;
    }

    void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & EnemyLayer) == 0) return;

        // find BaseEnemy if present
        var enemy = other.GetComponentInParent<BaseEnemy>();
        if (enemy == null) return;

        int id = enemy.GetInstanceID();
        if (_hitIds.Contains(id)) return;
        _hitIds.Add(id);

        // provide a safe callback to owner
        Owner?.OnHitEnemy(enemy, other.transform.position);
    }

    // optional visual debug - draw sphere
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, Radius);
    }
}
