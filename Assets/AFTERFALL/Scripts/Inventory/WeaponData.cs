// WeaponData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// What every weapon has. "abstract" means no asset can be a plain WeaponData;
// it must be a melee weapon or a firearm.

using UnityEngine;

public abstract class WeaponData : ItemData
{
    [Header("In the hand")]
    [Tooltip("Prefab shown in the right hand. Its own position and rotation set the grip.")]
    [SerializeField] private GameObject handModel;

    [Tooltip("Optional. Replaces the player's clips while held, such as two-handed swings.")]
    [SerializeField] private AnimatorOverrideController animations;

    [Header("Feel")]
    [SerializeField] private WeaponFeedback feedback = new WeaponFeedback();

    public WeaponFeedback Feedback => feedback;
    public GameObject HandModel => handModel;
    public AnimatorOverrideController Animations => animations;

    // Weapons never stack: each one has its own slot and its own state.
    public override int MaxStack => 1;
}
