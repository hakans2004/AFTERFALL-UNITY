// PlayerAnimator.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Tells the Animator what the character is doing, so it can pick the right clip.
// It only READS the other scripts. None of them know that animations exist.
//
// Base layer (whole body):   walking, crouching, aiming
// Upper Body layer (arms):   melee swing, fire, reload, hit reaction

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCrouch))]
[RequireComponent(typeof(PlayerMelee))]
[RequireComponent(typeof(PlayerFirearm))]
[RequireComponent(typeof(PlayerEquipment))]
[RequireComponent(typeof(Health))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;       // on the character model (child object)

    [Header("Clips")]
    [Tooltip("Standing reload clip. Its length is used to fit it to the gun's Reload Time.")]
    [SerializeField] private AnimationClip standReloadClip;

    [Tooltip("Crouched reload clip. It can have a different length from the standing one.")]
    [SerializeField] private AnimationClip crouchReloadClip;

    [Tooltip("Item clips. Their length is used to fit them to the item's Use Time.")]
    [SerializeField] private AnimationClip eatClip;
    [SerializeField] private AnimationClip drinkClip;
    [SerializeField] private AnimationClip bandageClip;

    [Header("Smoothing")]
    [SerializeField] private float dampTime = 0.1f;   // seconds, higher = softer blending

    // Animator parameters can be found by name or by number (hash).
    // Turning the name into a number once is faster than sending text every frame.
    private static readonly int MoveXId = Animator.StringToHash("MoveX");
    private static readonly int MoveYId = Animator.StringToHash("MoveY");
    private static readonly int IsCrouchingId = Animator.StringToHash("IsCrouching");
    private static readonly int IsAimingId = Animator.StringToHash("IsAiming");
    private static readonly int IsReloadingId = Animator.StringToHash("IsReloading");
    private static readonly int ReloadSpeedId = Animator.StringToHash("ReloadSpeed");
    private static readonly int AttackId = Animator.StringToHash("Attack");
    private static readonly int FireId = Animator.StringToHash("Fire");
    private static readonly int HitId = Animator.StringToHash("Hit");
    private static readonly int IsUsingId = Animator.StringToHash("IsUsing");
    private static readonly int UseTypeId = Animator.StringToHash("UseType");
    private static readonly int UseSpeedId = Animator.StringToHash("UseSpeed");

    private PlayerItemUse itemUse;
    private bool hasUseParameters;      // false until you add them to the Animator

    private CharacterController controller;
    private PlayerCrouch crouch;
    private PlayerMelee melee;
    private PlayerFirearm firearm;
    private PlayerEquipment equipment;
    private Health health;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        crouch = GetComponent<PlayerCrouch>();
        melee = GetComponent<PlayerMelee>();
        firearm = GetComponent<PlayerFirearm>();
        equipment = GetComponent<PlayerEquipment>();
        health = GetComponent<Health>();

        // "+=" means: call my method when this event happens.
        melee.Attacked += PlayAttack;
        firearm.Fired += PlayFire;
        health.Damaged += PlayHit;

        // Our code moves the player, so the animation must not move it too.
        animator.applyRootMotion = false;
    }

    private void Start()
    {
        itemUse = GetComponent<PlayerItemUse>();

        // Setting a parameter that does not exist fills the Console with
        // warnings, so check first. The animations can be added later.
        int found = 0;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            int id = parameter.nameHash;
            if (id == IsUsingId || id == UseTypeId || id == UseSpeedId) found++;
        }

        hasUseParameters = found == 3;
    }

    private void OnDestroy()
    {
        // Always unsubscribe what was subscribed.
        melee.Attacked -= PlayAttack;
        firearm.Fired -= PlayFire;
        health.Damaged -= PlayHit;
    }

    // A "trigger" is a one-time signal: the Animator uses it up.
    private void PlayAttack() => animator.SetTrigger(AttackId);
    private void PlayFire() => animator.SetTrigger(FireId);

    private void PlayHit()
    {
        // Hunger and thirst also damage, but they have no push direction.
        if (health.LastHitPush == Vector3.zero) return;

        // The clip we have is an AIMING hit reaction. It is also skipped during
        // a reload, so the reload animation stays in time with the real reload.
        if (!firearm.IsAiming || firearm.IsReloading) return;

        animator.SetTrigger(HitId);
    }

    // LateUpdate runs after every Update, so the player has already moved.
    private void LateUpdate()
    {
        // controller.velocity is in world directions (north, east...).
        // Convert it to the character's own directions (right, forward).
        Vector3 localVelocity = transform.InverseTransformDirection(controller.velocity);

        // Values are in metres per second: x = sideways, z = forward / back.
        animator.SetFloat(MoveXId, localVelocity.x, dampTime, Time.deltaTime);
        animator.SetFloat(MoveYId, localVelocity.z, dampTime, Time.deltaTime);
        animator.SetBool(IsCrouchingId, crouch.IsCrouching);
        animator.SetBool(IsAimingId, firearm.IsAiming);

        // A bool, not a trigger: switching weapons cancels the reload,
        // and the animation then stops too.
        animator.SetBool(IsReloadingId, firearm.IsReloading);
        animator.SetFloat(ReloadSpeedId, ReloadSpeed());

        UpdateItemUse();
    }

    private void UpdateItemUse()
    {
        if (!hasUseParameters || itemUse == null) return;

        animator.SetBool(IsUsingId, itemUse.IsUsing);
        if (!itemUse.IsUsing) return;

        ConsumableData item = itemUse.Item;
        animator.SetInteger(UseTypeId, (int)item.Animation);

        AnimationClip clip = item.Animation == UseAnimation.Eat ? eatClip
            : item.Animation == UseAnimation.Drink ? drinkClip
            : bandageClip;

        animator.SetFloat(UseSpeedId, clip != null ? clip.length / item.UseTime : 1f);
    }

    // Example: a 3 second clip and a 1.8 second reload play at 3 / 1.8 = 1.67x.
    private float ReloadSpeed()
    {
        FirearmData gun = equipment.Firearm;

        // Pick the clip for the current stance: "condition ? if true : if false".
        AnimationClip reloadClip = crouch.IsCrouching ? crouchReloadClip : standReloadClip;

        if (gun == null || reloadClip == null || gun.ReloadTime <= 0f) return 1f;

        return reloadClip.length / gun.ReloadTime;
    }
}