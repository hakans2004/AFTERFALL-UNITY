// PlayerInventory.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// Holds the items and applies their effects. It knows nothing about the screen.

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
[RequireComponent(typeof(SurvivalStats))]
public class PlayerInventory : MonoBehaviour
{
    // One slot = one kind of item and how many of it.
    // Data that differs between two copies of an item is stored here,
    // never in the asset, because every copy shares the asset.
    public class Slot
    {
        public ItemData Item;
        public int Count;
        public int LoadedRounds;      // firearms: rounds in this gun's magazine
    }

    [SerializeField, Range(1, 9)] private int capacity = 8;  // number keys 1-9

    private readonly List<Slot> slots = new List<Slot>();

    // IReadOnlyList lets other scripts look, but not add or remove.
    public IReadOnlyList<Slot> Slots => slots;
    public int Capacity => capacity;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();

        // Handles the time it takes to eat, drink or bandage.
        if (!TryGetComponent(out PlayerItemUse _))
        {
            gameObject.AddComponent<PlayerItemUse>();
        }
    }

    // Adds one weapon and returns its slot, or null if the inventory is full.
    public Slot AddWeapon(WeaponData weapon)
    {
        return Add(weapon, 1) == 0 ? slots[slots.Count - 1] : null;
    }

    // Returns the amount that did not fit (0 = everything was taken).
    public int Add(ItemData item, int amount)
    {
        // 1) Top up stacks of the same item.
        foreach (Slot slot in slots)
        {
            if (slot.Item != item) continue;

            int moved = Mathf.Min(amount, item.MaxStack - slot.Count);
            slot.Count += moved;
            amount -= moved;
        }

        // 2) Put the rest into new slots while there is room.
        while (amount > 0 && slots.Count < capacity)
        {
            int moved = Mathf.Min(amount, item.MaxStack);
            slots.Add(new Slot { Item = item, Count = moved });
            amount -= moved;
        }

        return amount;
    }

    // How many of this item are carried, counting every slot.
    public int Count(ItemData item)
    {
        int total = 0;

        foreach (Slot slot in slots)
        {
            if (slot.Item == item) total += slot.Count;
        }

        return total;
    }

    // Takes up to "amount" of an item. Returns how many were really taken.
    public int Remove(ItemData item, int amount)
    {
        int taken = 0;

        // Backwards, so removing an empty slot does not skip the next one.
        for (int i = slots.Count - 1; i >= 0 && taken < amount; i--)
        {
            if (slots[i].Item != item) continue;

            int moved = Mathf.Min(amount - taken, slots[i].Count);
            slots[i].Count -= moved;
            taken += moved;

            if (slots[i].Count <= 0) slots.RemoveAt(i);
        }

        return taken;
    }

    // Uses one item from the slot with this index (0 = first).
    public void Use(int index)
    {
        if (health.IsDead || index < 0 || index >= slots.Count) return;

        Slot slot = slots[index];

        // Weapons are not used up: they move into the hand.
        if (slot.Item is WeaponData)
        {
            // Reaching for a weapon stops eating or bandaging.
            if (TryGetComponent(out PlayerItemUse itemUse)) itemUse.Cancel();

            if (TryGetComponent(out PlayerEquipment equipment)) equipment.Equip(slot);
            return;
        }

        // Food and medicine take time: PlayerItemUse applies them at the end.
        if (slot.Item is ConsumableData consumable)
        {
            if (TryGetComponent(out PlayerItemUse user)) user.Begin(consumable);
            return;
        }

        // Each kind of item decides what "use" means.
        if (!slot.Item.Use(gameObject)) return;

        slot.Count--;

        if (slot.Count <= 0)
        {
            slots.RemoveAt(index);
        }
    }
}