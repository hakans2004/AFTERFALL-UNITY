// ZombieType.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// The numbers that make one kind of zombie different. All types share the
// same prefab and scripts; only this data asset changes.

using UnityEngine;

[CreateAssetMenu(fileName = "NewZombieType", menuName = "Afterfall/Zombie Type")]
public class ZombieType : ScriptableObject
{
    [Header("Body")]
    [Tooltip("This type's own model. Empty = the spawner's Zombie Prefab.")]
    [SerializeField] private ZombieAI prefab;
    [SerializeField] private float maxHealth = 100f;

    [Header("Headshots")]
    [SerializeField] private bool headshotKills = true;
    [SerializeField] private float headDamageMultiplier = 2f;   // used if it does not kill

    [Header("Movement (metres per second)")]
    [SerializeField] private float wanderSpeed = 0.8f;
    [SerializeField] private float chaseSpeed = 2f;
    [SerializeField] private float runAnimationSpeed = 1f;      // keeps feet from sliding

    [Header("Combat")]
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float staggerDuration = 1.4f;

    [Header("Voice")]
    [SerializeField] private ZombieSounds sounds;               // can be shared by types
    [SerializeField] private float voicePitch = 1f;             // higher = shriller

    [Header("Look (to tell types apart)")]
    [SerializeField] private bool useTint;
    [SerializeField] private Color tint = Color.white;

    public ZombieAI Prefab => prefab;
    public ZombieSounds Sounds => sounds;
    public float VoicePitch => voicePitch;
    public float MaxHealth => maxHealth;
    public bool HeadshotKills => headshotKills;
    public float HeadDamageMultiplier => headDamageMultiplier;
    public float WanderSpeed => wanderSpeed;
    public float ChaseSpeed => chaseSpeed;
    public float RunAnimationSpeed => runAnimationSpeed;
    public float AttackDamage => attackDamage;
    public float StaggerDuration => staggerDuration;
    public bool UseTint => useTint;
    public Color Tint => tint;
}