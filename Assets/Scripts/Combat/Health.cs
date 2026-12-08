using System;
using UnityEngine;

// Anything that can take damage: enemies, the core, placed blocks.
public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    [Tooltip("Coins given to the player when this dies (use for enemies).")]
    public float coinReward = 0f;
    [Tooltip("Destroy the GameObject when health hits 0.")]
    public bool destroyOnDeath = true;

    public float Current { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<Health> OnDeath;
    public event Action<Health, float> OnDamaged;

    void Awake()
    {
        Current = maxHealth;
    }

    // Sets max health and refills to it (use after AddComponent at runtime).
    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        Current = value;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        Current = Mathf.Max(0f, Current - amount);
        OnDamaged?.Invoke(this, amount);

        if (Current <= 0f) Die();
    }

    void Die()
    {
        IsDead = true;

        if (coinReward > 0f)
        {
            var shop = FindFirstObjectByType<ShopManagerScript>(FindObjectsInactive.Include);
            if (shop != null) shop.AddCoins(coinReward);
        }

        OnDeath?.Invoke(this);

        if (destroyOnDeath) Destroy(gameObject);
    }
}
