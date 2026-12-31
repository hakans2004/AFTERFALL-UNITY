// FirearmData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// The numbers that make one gun different from another.

using UnityEngine;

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
