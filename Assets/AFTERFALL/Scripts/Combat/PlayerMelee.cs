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
[RequireComponent(typeof(PlayerEquipment))]
public class PlayerMelee : MonoBehaviour
{
    // Damage, reach and timing now live in each weapon's MeleeWeaponData asset.
    [SerializeField] private LayerMask targetLayers;        // set to "Zombie"

    public event Action Attacked;                           // used by PlayerAnimator
    public event Action<bool> TargetHit;                    // true = it killed
    public bool IsAttacking { get; private set; }

    // The weapon of the current or last swing.
    public MeleeWeaponData SwungWeapon => weapon;

    // Seconds since the swing started. Used to time the whoosh sound.
    public float SwingTime => timer;

    private PlayerInputReader input;
    private PlayerStamina stamina;
    private PlayerCrouch crouch;
    private PlayerFirearm firearm;
    private PlayerEquipment equipment;
    private MeleeWeaponData weapon;       // the one being swung
    private PlayerItemUse itemUse;

    private float timer;
    private bool hasHit;

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        stamina = GetComponent<PlayerStamina>();
        crouch = GetComponent<PlayerCrouch>();
        firearm = GetComponent<PlayerFirearm>();
        equipment = GetComponent<PlayerEquipment>();
    }

    // Start, because PlayerInventory adds PlayerItemUse in its Awake.
    private void Start() => itemUse = GetComponent<PlayerItemUse>();

    private void Update()
    {
        if (IsAttacking)
        {
            UpdateSwing();
        }
        // Only with a melee weapon in hand.
        else if (input.AttackPressed && !stamina.IsExhausted
            && equipment.Melee != null && !firearm.IsBusy
            && (itemUse == null || !itemUse.IsUsing))
        {
            StartSwing();
        }
    }

    private void StartSwing()
    {
        // Swinging stands the player up. Under a low ceiling, no swing.
        crouch.TryStand();
        if (crouch.IsCrouching) return;

        weapon = equipment.Melee;
        IsAttacking = true;
        hasHit = false;
        timer = 0f;

        stamina.Use(weapon.StaminaCost);
        Attacked?.Invoke();
    }

    private void UpdateSwing()
    {
        timer += Time.deltaTime;

        // Using 0 stamina costs nothing, but restarts the recovery delay,
        // so stamina cannot refill in the middle of a swing.
        stamina.Use(0f);

        if (!hasHit && timer >= weapon.HitDelay)
        {
            hasHit = true;
            ApplyHit();
        }

        if (timer >= weapon.SwingDuration)
        {
            IsAttacking = false;
        }
    }

    private void ApplyHit()
    {
        Vector3 origin = transform.position + Vector3.up * weapon.HitHeight;

        // Every collider on the target layers within reach.
        Collider[] colliders = Physics.OverlapSphere(
            origin, weapon.Range, targetLayers, QueryTriggerInteraction.Ignore);

        // A HashSet stores each item once, so nobody is damaged twice per swing.
        var damaged = new HashSet<Health>();
        bool hitSomething = false;
        bool killed = false;

        foreach (Collider other in colliders)
        {
            Health health = other.GetComponentInParent<Health>();
            if (health == null) continue;

            // Only targets in front of the player, ignoring height difference.
            Vector3 direction = other.transform.position - transform.position;
            direction.y = 0f;

            if (Vector3.Angle(transform.forward, direction) > weapon.HitAngle * 0.5f) continue;

            if (!health.IsDead && damaged.Add(health))
            {
                // The point on the target nearest to the swing, pushed away from us.
                Vector3 hitPoint = other.ClosestPoint(origin);
                health.TakeDamage(weapon.Damage, hitPoint,
                    direction.normalized * weapon.HitPush);

                hitSomething = true;
                killed |= health.IsDead;
            }
        }

        // Once per swing, however many were hit.
        if (hitSomething) TargetHit?.Invoke(killed);
    }
}