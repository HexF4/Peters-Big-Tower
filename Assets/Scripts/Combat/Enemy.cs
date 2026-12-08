using System.Collections.Generic;
using UnityEngine;

// Walks toward the Core. If a placed block is in the way it stops and chews
// through it, so building walls actually slows enemies down.
[RequireComponent(typeof(Health))]
public class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> All = new List<Enemy>();

    public float moveSpeed = 2.5f;
    public float damage = 10f;
    public float attackInterval = 1f;
    [Tooltip("How close to the core before attacking it.")]
    public float coreAttackRange = 1.5f;
    [Tooltip("How far ahead to look for blocks in the way.")]
    public float blockCheckDistance = 0.8f;
    [Tooltip("Health given to placed blocks that don't already have a Health component.")]
    public float defaultBlockHealth = 50f;
    public LayerMask groundMask = ~0;

    public Health Health { get; private set; }

    float attackTimer;
    float halfHeight = 1f;

    void Awake()
    {
        Health = GetComponent<Health>();
        var col = GetComponent<Collider>();
        if (col != null) halfHeight = col.bounds.extents.y;
    }

    void OnEnable() { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Update()
    {
        Core core = Core.Instance;
        if (core == null || core.Health.IsDead) return;

        attackTimer -= Time.deltaTime;

        Vector3 toCore = core.transform.position - transform.position;
        toCore.y = 0f;
        float dist = toCore.magnitude;

        if (dist > 0.01f)
            transform.rotation = Quaternion.LookRotation(toCore / dist);

        // At the core: hit it.
        if (dist <= coreAttackRange)
        {
            TryAttack(core.Health);
            return;
        }

        // Block in the way: hit it.
        Health blocker = FindBlocker();
        if (blocker != null)
        {
            TryAttack(blocker);
            return;
        }

        // Otherwise walk toward the core and stick to the ground.
        Vector3 pos = transform.position + (toCore / dist) * moveSpeed * Time.deltaTime;
        // Start inside our own collider so the ray ignores it.
        Vector3 rayStart = pos + Vector3.up * (halfHeight * 0.5f);
        if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, halfHeight + 3f, groundMask, QueryTriggerInteraction.Ignore)
            && !hit.collider.CompareTag("RealBlock"))
        {
            pos.y = hit.point.y + halfHeight;
        }
        transform.position = pos;
    }

    Health FindBlocker()
    {
        Vector3 origin = transform.position;
        // Check at foot and chest height so 1-high walls still block.
        for (int i = 0; i < 2; i++)
        {
            Vector3 o = origin + Vector3.up * (i == 0 ? -halfHeight * 0.5f : halfHeight * 0.5f);
            if (Physics.Raycast(o, transform.forward, out RaycastHit hit, blockCheckDistance + 0.5f,
                    ~0, QueryTriggerInteraction.Ignore)
                && hit.collider.CompareTag("RealBlock"))
            {
                var h = hit.collider.GetComponentInParent<Health>();
                if (h == null)
                {
                    h = hit.collider.gameObject.AddComponent<Health>();
                    h.SetMaxHealth(defaultBlockHealth);
                }
                return h;
            }
        }
        return null;
    }

    void TryAttack(Health target)
    {
        if (attackTimer > 0f) return;
        attackTimer = attackInterval;
        target.TakeDamage(damage);
    }
}
