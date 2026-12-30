// LootContainer.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// A crate or cabinet that can be searched. The contents are rolled at the
// first search. Anything that does not fit stays inside for later.

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class LootContainer : MonoBehaviour, IInteractable
{
    // One line of the loot table. [Serializable] shows it in the Inspector.
    [Serializable]
    private class LootEntry
    {
        public ItemData item;
        [Min(1)] public int minCount = 1;
        [Min(1)] public int maxCount = 1;
        [Range(0f, 100f)] public float chance = 50f;     // percent
    }

    [SerializeField] private string containerName = "Crate";
    [SerializeField] private LootEntry[] possibleLoot;

    // "static" = one event shared by all containers, so the HUD
    // does not need a reference to each of them.
    public static event Action<string> Searched;

    // What is still inside.
    private readonly List<PlayerInventory.Slot> contents = new List<PlayerInventory.Slot>();
    private bool isSearched;

    private bool IsEmpty => isSearched && contents.Count == 0;

    public string Prompt
    {
        get
        {
            if (IsEmpty) return containerName + " (empty)";

            return (isSearched ? "Take the rest from " : "Search ") + containerName;
        }
    }

    public void Interact(GameObject user)
    {
        if (IsEmpty || !user.TryGetComponent(out PlayerInventory inventory)) return;

        if (!isSearched)
        {
            RollLoot();
            isSearched = true;

            if (contents.Count == 0)
            {
                Searched?.Invoke("Nothing useful");
                return;
            }
        }

        TakeAll(inventory);
    }

    // Decides what is in the container.
    private void RollLoot()
    {
        foreach (LootEntry entry in possibleLoot)
        {
            // Random.value is 0..1, so multiply to compare with a percentage.
            if (entry.item == null || UnityEngine.Random.value * 100f >= entry.chance) continue;

            // For whole numbers the upper limit is excluded, hence + 1.
            int max = Mathf.Max(entry.minCount, entry.maxCount);
            int count = UnityEngine.Random.Range(entry.minCount, max + 1);

            if (count > 0)
            {
                contents.Add(new PlayerInventory.Slot { Item = entry.item, Count = count });
            }
        }
    }

    private void TakeAll(PlayerInventory inventory)
    {
        var message = new StringBuilder();
        bool somethingLeft = false;

        // Backwards, because emptied entries are removed.
        for (int i = contents.Count - 1; i >= 0; i--)
        {
            PlayerInventory.Slot slot = contents[i];
            int leftOver = inventory.Add(slot.Item, slot.Count);
            int taken = slot.Count - leftOver;

            if (taken > 0)
            {
                message.Append("+").Append(taken).Append(' ')
                    .Append(slot.Item.DisplayName).Append('\n');
            }

            slot.Count = leftOver;

            if (leftOver > 0) somethingLeft = true;
            else contents.RemoveAt(i);
        }

        if (somethingLeft) message.Append("Inventory full");

        Searched?.Invoke(message.ToString());
    }
}
