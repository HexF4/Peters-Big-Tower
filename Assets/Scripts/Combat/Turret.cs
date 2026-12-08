using UnityEngine;

// Shoots the closest enemy in range. Put it on any object; set "head" to the
// part that should rotate (optional) and "muzzle" to where shots come from.
public class Turret : MonoBehaviour
{
    public float range = 12f;
    public float damage = 10f;
    public float fireRate = 2f; // shots per second
    public float turnSpeed = 360f;
    public Transform head;
    public Transform muzzle;
    [Tooltip("Optional: a LineRenderer for a quick shot tracer.")]
    public LineRenderer tracer;
    public float tracerTime = 0.05f;
    public AudioSource shotSound;

    float cooldown;
    float tracerTimer;
    Enemy target;

    void Update()
    {
        cooldown -= Time.deltaTime;

        if (tracer != null && tracer.enabled)
        {
            tracerTimer -= Time.deltaTime;
            if (tracerTimer <= 0f) tracer.enabled = false;
        }

        if (target == null || !InRange(target)) target = FindClosest();
        if (target == null) return;

        Transform pivot = head != null ? head : transform;
        Vector3 dir = target.transform.position - pivot.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            pivot.rotation = Quaternion.RotateTowards(pivot.rotation,
                Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
        }

        if (cooldown <= 0f)
        {
            cooldown = 1f / Mathf.Max(0.01f, fireRate);
            Fire();
        }
    }

    bool InRange(Enemy e)
    {
        return (e.transform.position - transform.position).sqrMagnitude <= range * range;
    }

    Enemy FindClosest()
    {
        Enemy best = null;
        float bestSqr = range * range;
        foreach (var e in Enemy.All)
        {
            float d = (e.transform.position - transform.position).sqrMagnitude;
            if (d <= bestSqr)
            {
                bestSqr = d;
                best = e;
            }
        }
        return best;
    }

    void Fire()
    {
        Vector3 from = muzzle != null ? muzzle.position : transform.position + Vector3.up;
        Vector3 to = target.transform.position;

        if (tracer != null)
        {
            tracer.positionCount = 2;
            tracer.SetPosition(0, from);
            tracer.SetPosition(1, to);
            tracer.enabled = true;
            tracerTimer = tracerTime;
        }
        if (shotSound != null) shotSound.Play();

        target.Health.TakeDamage(damage);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}
