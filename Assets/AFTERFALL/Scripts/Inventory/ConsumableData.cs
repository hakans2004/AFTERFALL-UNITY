// ConsumableData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// Food, drink and medicine: used up when used.

using UnityEngine;

[CreateAssetMenu(fileName = "NewConsumable", menuName = "Afterfall/Items/Consumable")]
public class ConsumableData : ItemData
{
    [Header("Effects when used")]
    [SerializeField] private float hungerRestore;
    [SerializeField] private float thirstRestore;
    [SerializeField] private float healthRestore;

    // "override" replaces the parent's version of this method.
    public override bool Use(GameObject user)
    {
        if (!user.TryGetComponent(out SurvivalStats survival)
            || !user.TryGetComponent(out Health health))
        {
            return false;
        }

        survival.Eat(hungerRestore);
        survival.Drink(thirstRestore);
        health.Heal(healthRestore);
        return true;
    }
}
