// ItemPickup.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// An item lying in the world.

using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ItemPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData item;
    [SerializeField, Min(1)] private int quantity = 1;

    public string Prompt => quantity > 1
        ? "Pick up " + item.DisplayName + " x" + quantity
        : "Pick up " + item.DisplayName;

    public void Interact(GameObject user)
    {
        if (!user.TryGetComponent(out PlayerInventory inventory)) return;

        // Add returns how many did NOT fit.
        quantity = inventory.Add(item, quantity);

        if (quantity <= 0)
        {
            Destroy(gameObject);
        }
    }
}
