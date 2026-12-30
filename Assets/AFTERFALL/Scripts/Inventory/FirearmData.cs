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
    public AmmoData Ammo => ammo;
    public int MagazineSize => magazineSize;
    public float ReloadTime => reloadTime;
    public float NoiseRadius => noiseRadius;
    public float NoiseDuration => noiseDuration;
}
