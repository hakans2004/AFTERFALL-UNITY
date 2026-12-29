// SurvivalStats.cs
// Folder: Assets/Afterfall/Scripts/Survival/
//
// Hunger and thirst slowly run down. 100 = fine, 0 = empty.
//   Thirsty  -> stamina recovers more slowly
//   Empty    -> health is slowly lost
// Balanced on purpose: a pressure to manage, not a constant chore.

using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(PlayerStamina))]
public class SurvivalStats : MonoBehaviour
{
    private const float Max = 100f;

    [Header("Current values")]
    [SerializeField, Range(0f, Max)] private float hunger = Max;
    [SerializeField, Range(0f, Max)] private float thirst = Max;

    [Header("Loss per real minute")]
    [SerializeField] private float hungerPerMinute = 4f;            // empty in 25 minutes
    [SerializeField] private float thirstPerMinute = 6f;            // empty in about 17 minutes

    [Header("Effects")]
    [SerializeField] private float lowThirstLevel = 25f;
    [SerializeField] private float lowThirstRecovery = 0.5f;        // half speed
    [SerializeField] private float emptyDamagePerSecond = 0.5f;     // per empty stat

    public float HungerNormalized => hunger / Max;
    public float ThirstNormalized => thirst / Max;

    private Health health;
    private PlayerStamina stamina;
    private float damageTimer;

    private void Awake()
    {
        health = GetComponent<Health>();
        stamina = GetComponent<PlayerStamina>();
    }

    private void Update()
    {
        if (health.IsDead) return;

        // "per minute / 60" = per second; "* deltaTime" = this frame's share.
        hunger = Mathf.Max(0f, hunger - hungerPerMinute / 60f * Time.deltaTime);
        thirst = Mathf.Max(0f, thirst - thirstPerMinute / 60f * Time.deltaTime);

        stamina.RecoveryMultiplier = thirst < lowThirstLevel ? lowThirstRecovery : 1f;

        ApplyEmptyDamage();
    }

    // Damage is applied once per second instead of every frame.
    private void ApplyEmptyDamage()
    {
        int emptyStats = (hunger <= 0f ? 1 : 0) + (thirst <= 0f ? 1 : 0);

        if (emptyStats == 0)
        {
            damageTimer = 0f;
            return;
        }

        damageTimer += Time.deltaTime;

        if (damageTimer >= 1f)
        {
            damageTimer -= 1f;
            health.TakeDamage(emptyDamagePerSecond * emptyStats);
        }
    }

    // Food and drink items will call these once the inventory exists.
    public void Eat(float amount) => hunger = Mathf.Clamp(hunger + amount, 0f, Max);
    public void Drink(float amount) => thirst = Mathf.Clamp(thirst + amount, 0f, Max);
}
