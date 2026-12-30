// ItemData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// The base of every item. Special kinds of item are built on top of it:
//   ItemData          plain things such as materials
//     ConsumableData  food, drink, medicine
//     AmmoData        ammunition
//     WeaponData      anything held in the hand
//       MeleeWeaponData / FirearmData
// This is "inheritance": each child has everything its parent has, plus its own.

using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Afterfall/Items/Basic Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string displayName = "Item";
    [SerializeField, Min(1)] private int maxStack = 5;       // how many fit in one slot

    // Read-only, so the game cannot change the asset by accident.
    public string DisplayName => displayName;

    // "virtual" lets a child class answer differently.
    public virtual int MaxStack => maxStack;

    // Called when the player uses the item from the inventory.
    // Returns true if one of it was used up.
    public virtual bool Use(GameObject user) => false;
}
