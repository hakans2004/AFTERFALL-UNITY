// ZombieSounds.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// One set of zombie clips. Several zombie types can share it, so the clips
// are assigned only once. Each type changes the pitch to sound different.

using UnityEngine;

[CreateAssetMenu(fileName = "NewZombieSounds", menuName = "Afterfall/Zombie Sounds")]
public class ZombieSounds : ScriptableObject
{
    [Header("Clips (with several, a random one plays)")]
    [SerializeField] private AudioClip[] idle;
    [SerializeField] private AudioClip[] alert;
    [SerializeField] private AudioClip[] attack;
    [SerializeField] private AudioClip[] hurt;
    [SerializeField] private AudioClip[] death;
    [SerializeField] private AudioClip[] headshotDeath;
    [SerializeField] private AudioClip chaseLoop;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float voiceVolume = 0.9f;
    [SerializeField, Range(0f, 1f)] private float chaseVolume = 0.4f;

    [Header("Seconds between idle noises (random)")]
    [SerializeField] private float minIdleGap = 4f;
    [SerializeField] private float maxIdleGap = 10f;

    [Header("Distance (metres)")]
    [SerializeField] private float fullVolumeDistance = 2f;
    [SerializeField] private float silentDistance = 25f;

    public AudioClip[] Idle => idle;
    public AudioClip[] Alert => alert;
    public AudioClip[] Attack => attack;
    public AudioClip[] Hurt => hurt;
    public AudioClip[] Death => death;
    public AudioClip[] HeadshotDeath => headshotDeath;
    public AudioClip ChaseLoop => chaseLoop;
    public float VoiceVolume => voiceVolume;
    public float ChaseVolume => chaseVolume;
    public float MinIdleGap => minIdleGap;
    public float MaxIdleGap => maxIdleGap;
    public float FullVolumeDistance => fullVolumeDistance;
    public float SilentDistance => silentDistance;
}