// ItemData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// A ScriptableObject is a data file that lives in your project.
// Each item type (water, canned food...) is one such file, so new items
// can be made in the Editor without writing any code.

using UnityEngine;

// Adds: Create -> Afterfall -> Item
[CreateAssetMenu(fileName = "NewItem", menuName = "Afterfall/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string displayName = "Item";
    [SerializeField, Min(1)] private int maxStack = 5;       // how many fit in one slot

    [Tooltip("Untick for items that cannot be eaten or applied, such as ammo.")]
    [SerializeField] private bool usable = true;

    [Header("Effects when used")]
    [SerializeField] private float hungerRestore;
    [SerializeField] private float thirstRestore;
    [SerializeField] private float healthRestore;

    // Read-only, so the game cannot change the asset by accident.
    public string DisplayName => displayName;
    public int MaxStack => maxStack;
    public bool Usable => usable;
    public float HungerRestore => hungerRestore;
    public float ThirstRestore => thirstRestore;
    public float HealthRestore => healthRestore;
}
