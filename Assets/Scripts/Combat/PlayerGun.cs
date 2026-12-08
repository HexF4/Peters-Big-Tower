using UnityEngine;

// Makes the gun actually hurt things. Put it on the gun tool object (the one
// ToolManager turns on with 1). Only fires while that object is active.
public class PlayerGun : MonoBehaviour
{
    public float damage = 15f;
    public float range = 60f;
    public float fireRate = 4f; // shots per second, held down
    public LayerMask hitMask = ~0;
    [Tooltip("Optional: the asset-pack gun script, so it plays muzzle flash/sound.")]
    public BigRookGames.Weapons.GunfireController gunfire;

    float cooldown;

    void Update()
    {
        cooldown -= Time.deltaTime;

        // Don't shoot while the shop menu has the cursor free.
        if (Cursor.lockState != CursorLockMode.Locked) return;
        if (!Input.GetMouseButton(0) || cooldown > 0f) return;

        cooldown = 1f / Mathf.Max(0.01f, fireRate);
        if (gunfire != null) gunfire.FireWeapon();

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            var enemy = hit.collider.GetComponentInParent<Enemy>();
            if (enemy != null) enemy.Health.TakeDamage(damage);
        }
    }
}
