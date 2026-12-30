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
    public class Slot
    {
        public ItemData Item;
        public int Count;
    }

    [SerializeField, Range(1, 9)] private int capacity = 8;  // number keys 1-9

    private readonly List<Slot> slots = new List<Slot>();

    // IReadOnlyList lets other scripts look, but not add or remove.
    public IReadOnlyList<Slot> Slots => slots;
    public int Capacity => capacity;

    private Health health;
    private SurvivalStats survival;

    private void Awake()
    {
        health = GetComponent<Health>();
        survival = GetComponent<SurvivalStats>();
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

        // Ammo and similar items are not used up by pressing their number.
        if (!slot.Item.Usable) return;

        survival.Eat(slot.Item.HungerRestore);
        survival.Drink(slot.Item.ThirstRestore);
        health.Heal(slot.Item.HealthRestore);

        slot.Count--;

        if (slot.Count <= 0)
        {
            slots.RemoveAt(index);
        }
    }
}
