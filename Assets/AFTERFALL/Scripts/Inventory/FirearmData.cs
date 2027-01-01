// FirearmData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// The numbers that make one gun different from another.

using System;
using UnityEngine;

// One piece of a reload (magazine out, magazine in...) and when it is heard.
// [Serializable] lets Unity show it in the Inspector.
[Serializable]
public class ReloadSound
{
    public AudioClip clip;

    // A share of the reload, not seconds: 0.5 = halfway through. This way the
    // sounds still fit when you change Reload Time.
    [Range(0f, 0.95f)] public float time;
}

[CreateAssetMenu(fileName = "NewFirearm", menuName = "Afterfall/Items/Firearm")]
public class FirearmData : WeaponData
{
    [Header("Shooting")]
    [SerializeField] private float damage = 40f;
    [SerializeField] private float range = 60f;              // metres
    [SerializeField] private float timeBetweenShots = 0.35f;
    [SerializeField] private float recoilDegrees = 1.5f;
    [SerializeField] private float hitPush = 25f;

    [Header("Accuracy (degrees from the centre, lower is better)")]
    [SerializeField] private float minSpread = 0.4f;       // fully steadied
    [SerializeField] private float maxSpread = 5f;         // just raised
    [SerializeField] private float settleTime = 1.3f;      // seconds to steady
    [SerializeField] private float moveSpread = 3f;        // added while walking
    [SerializeField] private float shotSpread = 2.5f;      // added by each shot
    [SerializeField] private float sway = 0.8f;            // drift, degrees per second

    [Header("Ammo")]
    [SerializeField] private AmmoData ammo;
    [SerializeField, Min(1)] private int magazineSize = 12;
    [SerializeField] private float reloadTime = 1.8f;        // seconds

    [Header("Noise")]
    [SerializeField] private float noiseRadius = 40f;        // metres
    [SerializeField] private float noiseDuration = 0.6f;

    [Header("Sounds (with several clips, a random one plays)")]
    [SerializeField] private AudioClip[] fireSounds;
    [SerializeField] private AudioClip[] emptySounds;
    [SerializeField, Range(0f, 1f)] private float fireVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float handlingVolume = 0.7f;   // click and reload

    // Keep these in time order, earliest first.
    [SerializeField]
    private ReloadSound[] reloadSounds =
    {
        new ReloadSound { time = 0.02f },     // slide lock
        new ReloadSound { time = 0.18f },     // magazine out
        new ReloadSound { time = 0.40f },     // new magazine drawn
        new ReloadSound { time = 0.62f },     // magazine in
        new ReloadSound { time = 0.82f },     // slide released
    };

    public AudioClip[] FireSounds => fireSounds;
    public AudioClip[] EmptySounds => emptySounds;
    public float FireVolume => fireVolume;
    public float HandlingVolume => handlingVolume;
    public ReloadSound[] ReloadSounds => reloadSounds;

    public float Damage => damage;
    public float Range => range;
    public float TimeBetweenShots => timeBetweenShots;
    public float RecoilDegrees => recoilDegrees;
    public float HitPush => hitPush;
    public float MinSpread => minSpread;
    public float MaxSpread => maxSpread;
    public float SettleTime => settleTime;
    public float MoveSpread => moveSpread;
    public float ShotSpread => shotSpread;
    public float Sway => sway;
    public AmmoData Ammo => ammo;
    public int MagazineSize => magazineSize;
    public float ReloadTime => reloadTime;
    public float NoiseRadius => noiseRadius;
    public float NoiseDuration => noiseDuration;
}