// Health.cs
// Folder: Assets/Afterfall/Scripts/Common/
//
// Shared by the player and zombies (and later anything breakable).
// It only tracks health and ANNOUNCES what happened through events.
// Other scripts decide how to react (animation, AI, game over...).

using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;     // visible to watch in Play mode

    // An "event" is a list of methods to call when something happens.
    public event Action Damaged;                      // hurt, but still alive
    public event Action Died;

    public bool IsDead { get; private set; }

    // Where the last hit landed and how hard it pushed. Used by the ragdoll.
    public Vector3 LastHitPoint { get; private set; }
    public Vector3 LastHitPush { get; private set; }
    public float Normalized => currentHealth / maxHealth;   // 0 = dead, 1 = full

    public float MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // Used when a zombie type is applied. Also refills the health.
    public void SetMaxHealth(float value)
    {
        maxHealth = value;
        currentHealth = value;
    }

    // For damage without a direction, such as hunger.
    public void TakeDamage(float amount)
    {
        TakeDamage(amount, transform.position, Vector3.zero);
    }

    // For hits from weapons and attacks.
    public void TakeDamage(float amount, Vector3 hitPoint, Vector3 push)
    {
        if (IsDead || amount <= 0f)
        {
            return;
        }

        // Stored before the events run, so listeners can read them.
        LastHitPoint = hitPoint;
        LastHitPush = push;

        currentHealth = Mathf.Max(0f, currentHealth - amount);

        if (currentHealth <= 0f)
        {
            IsDead = true;
            Died?.Invoke();       // "?." = call only if somebody is listening
        }
        else
        {
            Damaged?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    // Right-click the component title in the Inspector (in Play mode)
    // to hurt this object. Useful until weapons exist (M3).
    [ContextMenu("Take 25 Damage")]
    private void TakeTestDamage()
    {
        TakeDamage(25f);
    }
}
