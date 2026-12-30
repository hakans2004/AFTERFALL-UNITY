// PlayerMelee.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// One swing = wind-up -> hit moment -> recovery.
// Damage happens at the hit moment, not when the button is pressed,
// which is what makes a weapon feel heavy.

using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerStamina))]
[RequireComponent(typeof(PlayerCrouch))]
public class PlayerMelee : MonoBehaviour
{
    [Header("Damage")]
    [SerializeField] private float damage = 34f;            // 3 hits kill a 100 health zombie

    [Header("Reach")]
    [SerializeField] private float range = 1.7f;            // metres
    [SerializeField] private float hitAngle = 100f;         // total cone in front, degrees
    [SerializeField] private float hitHeight = 1.0f;        // metres above the feet
    [SerializeField] private LayerMask targetLayers;        // set to "Zombie"

    [Header("Timing (seconds)")]
    [SerializeField] private float hitDelay = 0.45f;        // match the swing clip
    [SerializeField] private float swingDuration = 1.2f;

    [Header("Cost")]
    [SerializeField] private float staminaCost = 15f;

    public event Action Attacked;                           // used by PlayerAnimator
    public bool IsAttacking { get; private set; }

    private PlayerInputReader input;
    private PlayerStamina stamina;
    private PlayerCrouch crouch;
    private PlayerFirearm firearm;

    private float timer;
    private bool hasHit;

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        stamina = GetComponent<PlayerStamina>();
        crouch = GetComponent<PlayerCrouch>();
        firearm = GetComponent<PlayerFirearm>();
    }

    private void Update()
    {
        if (IsAttacking)
        {
            UpdateSwing();
        }
        // While aiming or reloading, the hands are busy with the pistol.
        else if (input.AttackPressed && !stamina.IsExhausted
            && (firearm == null || !firearm.IsBusy))
        {
            StartSwing();
        }
    }

    private void StartSwing()
    {
        // Swinging stands the player up. Under a low ceiling, no swing.
        crouch.TryStand();
        if (crouch.IsCrouching) return;

        IsAttacking = true;
        hasHit = false;
        timer = 0f;

        stamina.Use(staminaCost);
        Attacked?.Invoke();
    }

    private void UpdateSwing()
    {
        timer += Time.deltaTime;

        // Using 0 stamina costs nothing, but restarts the recovery delay,
        // so stamina cannot refill in the middle of a swing.
        stamina.Use(0f);

        if (!hasHit && timer >= hitDelay)
        {
            hasHit = true;
            ApplyHit();
        }

        if (timer >= swingDuration)
        {
            IsAttacking = false;
        }
    }

    [Header("Ragdoll")]
    [SerializeField] private float hitPush = 40f;     // how hard a kill throws the body

    private void ApplyHit()
    {
        Vector3 origin = transform.position + Vector3.up * hitHeight;

        // Every collider on the target layers within reach.
        Collider[] colliders = Physics.OverlapSphere(
            origin, range, targetLayers, QueryTriggerInteraction.Ignore);

        // A HashSet stores each item once, so nobody is damaged twice per swing.
        var damaged = new HashSet<Health>();

        foreach (Collider other in colliders)
        {
            Health health = other.GetComponentInParent<Health>();
            if (health == null) continue;

            // Only targets in front of the player, ignoring height difference.
            Vector3 direction = other.transform.position - transform.position;
            direction.y = 0f;

            if (Vector3.Angle(transform.forward, direction) > hitAngle * 0.5f) continue;

            if (damaged.Add(health))
            {
                // The point on the target nearest to the swing, pushed away from us.
                Vector3 hitPoint = other.ClosestPoint(origin);
                health.TakeDamage(damage, hitPoint, direction.normalized * hitPush);
            }
        }
    }
}