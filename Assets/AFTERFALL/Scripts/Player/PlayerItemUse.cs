// PlayerItemUse.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Eating, drinking and bandaging take time. The item takes effect, and is used
// up, only when the action FINISHES. Being hit or reaching for a weapon cancels
// it, and the item is kept. PlayerInventory adds this component by itself.

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerInventory))]
[RequireComponent(typeof(Health))]
public class PlayerItemUse : MonoBehaviour
{
    [Tooltip("Walking speed while using an item (metres per second).")]
    [SerializeField] private float moveSpeed = 1f;

    public bool IsUsing => Item != null;
    public ConsumableData Item { get; private set; }       // null = nothing in use
    public float Progress => IsUsing ? timer / Item.UseTime : 0f;   // 0 to 1
    public float MoveSpeed => moveSpeed;

    private PlayerInventory inventory;
    private Health health;
    private PlayerEquipment equipment;
    private PlayerMelee melee;
    private PlayerFirearm firearm;
    private AudioSource source;

    private float timer;

    // For each item: the time when it may be used again.
    private readonly Dictionary<ConsumableData, float> readyAt =
        new Dictionary<ConsumableData, float>();

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        health = GetComponent<Health>();
        equipment = GetComponent<PlayerEquipment>();
        melee = GetComponent<PlayerMelee>();
        firearm = GetComponent<PlayerFirearm>();

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;        // 2D: our own hands

        health.Damaged += HandleHurt;
        health.Died += Cancel;
    }

    private void OnDestroy()
    {
        health.Damaged -= HandleHurt;
        health.Died -= Cancel;
    }

    public void Begin(ConsumableData item)
    {
        // One thing at a time.
        if (IsUsing || health.IsDead) return;
        if (melee != null && melee.IsAttacking) return;
        if (firearm != null && firearm.IsReloading) return;

        // Still cooling down.
        if (readyAt.TryGetValue(item, out float time) && Time.time < time) return;

        Item = item;
        timer = 0f;

        if (equipment != null) equipment.SetModelVisible(false);
        PlaySound(item);
    }

    public void Cancel()
    {
        if (!IsUsing) return;

        source.Stop();
        Finish();
    }

    private void Update()
    {
        if (!IsUsing) return;

        timer += Time.deltaTime;
        if (timer < Item.UseTime) return;

        // Done: apply the effect and take one from the inventory.
        if (Item.Use(gameObject)) inventory.Remove(Item, 1);

        readyAt[Item] = Time.time + Item.Cooldown;
        Finish();
    }

    private void Finish()
    {
        Item = null;
        if (equipment != null) equipment.SetModelVisible(true);
    }

    private void HandleHurt()
    {
        // Hunger and thirst damage has no push and must not interrupt eating.
        if (health.LastHitPush != Vector3.zero) Cancel();
    }

    private void PlaySound(ConsumableData item)
    {
        AudioClip[] clips = item.UseSounds;
        if (clips == null || clips.Length == 0) return;

        source.clip = clips[Random.Range(0, clips.Length)];
        source.volume = item.UseVolume;
        source.Play();                   // Play, not PlayOneShot, so Cancel can stop it
    }
}