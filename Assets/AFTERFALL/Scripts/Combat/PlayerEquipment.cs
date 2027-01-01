// PlayerEquipment.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// Knows which weapon is in the player's hand. PlayerMelee and PlayerFirearm
// ask this script for the weapon's numbers.

using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
[RequireComponent(typeof(PlayerMelee))]
[RequireComponent(typeof(PlayerFirearm))]
public class PlayerEquipment : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;      // on the character model
    [SerializeField] private Transform hand;         // right hand bone; found if empty

    [Header("Carried at the start, first one in hand")]
    [SerializeField] private WeaponData[] startingWeapons;

    // The inventory slot of the held weapon (null = empty hands).
    public PlayerInventory.Slot EquippedSlot { get; private set; }

    // "as" gives null when the weapon is of the other kind.
    public MeleeWeaponData Melee => EquippedSlot?.Item as MeleeWeaponData;
    public FirearmData Firearm => EquippedSlot?.Item as FirearmData;

    private PlayerInventory inventory;
    private PlayerMelee melee;
    private PlayerFirearm firearm;
    private RuntimeAnimatorController normalAnimations;
    private GameObject model;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        melee = GetComponent<PlayerMelee>();
        firearm = GetComponent<PlayerFirearm>();
        normalAnimations = animator.runtimeAnimatorController;

        if (!TryGetComponent(out CombatFeedback _))
        {
            gameObject.AddComponent<CombatFeedback>();
        }

        // After CombatFeedback, which it uses.
        if (!TryGetComponent(out PlayerHurtFeedback _))
        {
            gameObject.AddComponent<PlayerHurtFeedback>();
        }

        if (!TryGetComponent(out BloodEffects _))
        {
            gameObject.AddComponent<BloodEffects>();
        }

        if (hand == null && animator.isHuman)
        {
            hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        }

        if (hand == null)
        {
            Debug.LogWarning("PlayerEquipment: drag the right hand bone into Hand.", this);
        }
    }

    private void Start()
    {
        foreach (WeaponData weapon in startingWeapons)
        {
            if (weapon == null) continue;

            PlayerInventory.Slot slot = inventory.AddWeapon(weapon);
            if (slot == null) continue;

            // Starting guns come loaded. Guns found later are empty.
            if (weapon is FirearmData gun) slot.LoadedRounds = gun.MagazineSize;

            if (EquippedSlot == null) Equip(slot);
        }
    }

    public void Equip(PlayerInventory.Slot slot)
    {
        // No switching in the middle of a swing.
        if (slot == EquippedSlot || melee.IsAttacking) return;
        if (!(slot.Item is WeaponData weapon)) return;

        firearm.CancelReload();
        EquippedSlot = slot;
        ShowModel(weapon);

        RuntimeAnimatorController wanted = weapon.Animations != null
            ? weapon.Animations
            : normalAnimations;

        // Only swap when needed, because swapping restarts the Animator.
        if (animator.runtimeAnimatorController != wanted)
        {
            animator.runtimeAnimatorController = wanted;
        }
    }

    // Hides the weapon while both hands are busy with an item.
    public void SetModelVisible(bool visible)
    {
        if (model != null) model.SetActive(visible);
    }

    private void ShowModel(WeaponData weapon)
    {
        if (model != null) Destroy(model);
        if (weapon.HandModel == null || hand == null) return;

        // "false" keeps the prefab's own position and rotation, relative to the hand.
        model = Instantiate(weapon.HandModel, hand, false);

        // A held weapon must not bump into the world.
        foreach (Collider part in model.GetComponentsInChildren<Collider>())
        {
            part.enabled = false;
        }
    }
}