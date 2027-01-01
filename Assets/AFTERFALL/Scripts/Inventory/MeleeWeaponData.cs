// MeleeWeaponData.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// The numbers that make one melee weapon feel different from another.

using UnityEngine;

[CreateAssetMenu(fileName = "NewMelee", menuName = "Afterfall/Items/Melee Weapon")]
public class MeleeWeaponData : WeaponData
{
    [Header("Damage")]
    [SerializeField] private float damage = 34f;
    [SerializeField] private float hitPush = 40f;          // how hard a kill throws the body

    [Header("Reach")]
    [SerializeField] private float range = 1.7f;           // metres
    [SerializeField] private float hitAngle = 100f;        // total cone in front, degrees
    [SerializeField] private float hitHeight = 1f;         // metres above the feet

    [Header("Timing (seconds)")]
    [SerializeField] private float hitDelay = 1f;          // match the swing clip
    [SerializeField] private float swingDuration = 2.3f;

    [Header("Cost")]
    [SerializeField] private float staminaCost = 15f;

    [Header("Sounds (with several clips, a random one plays)")]
    [SerializeField] private AudioClip[] swingSounds;
    [SerializeField] private AudioClip[] hitSounds;
    [Tooltip("The whoosh starts this many seconds before the hit moment.")]
    [SerializeField] private float swingSoundLead = 0.15f;
    [SerializeField, Range(0f, 1f)] private float swingVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.9f;

    public AudioClip[] SwingSounds => swingSounds;
    public AudioClip[] HitSounds => hitSounds;
    public float SwingSoundLead => swingSoundLead;
    public float SwingVolume => swingVolume;
    public float HitVolume => hitVolume;

    public float Damage => damage;
    public float HitPush => hitPush;
    public float Range => range;
    public float HitAngle => hitAngle;
    public float HitHeight => hitHeight;
    public float HitDelay => hitDelay;
    public float SwingDuration => swingDuration;
    public float StaminaCost => staminaCost;
}