// ConsumableData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// Food, drink and medicine: used up when used.

using UnityEngine;

// Which animation the character plays. The numbers go to the Animator.
public enum UseAnimation { Eat = 0, Drink = 1, Bandage = 2 }

[CreateAssetMenu(fileName = "NewConsumable", menuName = "Afterfall/Items/Consumable")]
public class ConsumableData : ItemData
{
    [Header("Effects when used")]
    [SerializeField] private float hungerRestore;
    [SerializeField] private float thirstRestore;
    [SerializeField] private float healthRestore;

    [Header("Using it (seconds)")]
    [SerializeField] private UseAnimation animation = UseAnimation.Eat;
    [SerializeField, Min(0.1f)] private float useTime = 3f;      // how long the action takes
    [SerializeField, Min(0f)] private float cooldown = 1f;       // wait before the same item again

    [Header("Sound (with several clips, a random one plays)")]
    [SerializeField] private AudioClip[] useSounds;
    [SerializeField, Range(0f, 1f)] private float useVolume = 0.8f;

    public UseAnimation Animation => animation;
    public float UseTime => useTime;
    public float Cooldown => cooldown;
    public AudioClip[] UseSounds => useSounds;
    public float UseVolume => useVolume;

    // Called when the action FINISHES.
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