// PlayerCombatAudio.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// Melee swings and hits (clips in each weapon's MeleeWeaponData asset) and
// bullet impacts (clips here). An empty list is simply silent, so the clips
// can be added later.

using UnityEngine;

[RequireComponent(typeof(PlayerMelee))]
[RequireComponent(typeof(PlayerFirearm))]
public class PlayerCombatAudio : MonoBehaviour
{
    [Header("Bullet impacts")]
    [SerializeField] private AudioClip[] fleshImpacts;
    [SerializeField] private AudioClip[] hardImpacts;
    [SerializeField, Range(0f, 1f)] private float impactVolume = 0.8f;
    [Tooltip("Impacts farther than this are silent (metres).")]
    [SerializeField] private float impactHearingDistance = 30f;

    private const int ImpactSourceCount = 4;     // impacts that can overlap

    private PlayerMelee melee;
    private PlayerFirearm firearm;

    private AudioSource meleeSource;
    private AudioSource[] impactSources;
    private int nextImpactSource;

    private bool swingPending;                   // whoosh not played yet

    private void Awake()
    {
        melee = GetComponent<PlayerMelee>();
        firearm = GetComponent<PlayerFirearm>();

        meleeSource = gameObject.AddComponent<AudioSource>();
        meleeSource.playOnAwake = false;
        meleeSource.spatialBlend = 0f;           // 2D: our own weapon

        // Separate objects, so each impact can be heard from where it landed.
        impactSources = new AudioSource[ImpactSourceCount];

        for (int i = 0; i < ImpactSourceCount; i++)
        {
            var holder = new GameObject("Impact Sound");
            AudioSource source = holder.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 1f;            // 3D
            source.rolloffMode = AudioRolloffMode.Linear;
            source.dopplerLevel = 0f;
            source.minDistance = 3f;
            source.maxDistance = impactHearingDistance;
            impactSources[i] = source;
        }

        melee.Attacked += BeginSwing;
        melee.TargetHit += PlayHit;
        firearm.Impacted += PlayImpact;
    }

    private void OnDestroy()
    {
        melee.Attacked -= BeginSwing;
        melee.TargetHit -= PlayHit;
        firearm.Impacted -= PlayImpact;
    }

    private void BeginSwing() => swingPending = true;

    // The whoosh belongs to the fast part of the swing, not the wind-up.
    private void LateUpdate()
    {
        if (!swingPending) return;

        // Dead, or the swing is over.
        if (!melee.enabled || !melee.IsAttacking)
        {
            swingPending = false;
            return;
        }

        MeleeWeaponData weapon = melee.SwungWeapon;
        if (melee.SwingTime < weapon.HitDelay - weapon.SwingSoundLead) return;

        swingPending = false;
        Play(meleeSource, weapon.SwingSounds, weapon.SwingVolume);
    }

    private void PlayHit(bool killed)
    {
        MeleeWeaponData weapon = melee.SwungWeapon;
        Play(meleeSource, weapon.HitSounds, weapon.HitVolume);
    }

    private void PlayImpact(Vector3 point, bool flesh)
    {
        // Take the sources in turn.
        AudioSource source = impactSources[nextImpactSource];
        nextImpactSource = (nextImpactSource + 1) % impactSources.Length;

        source.transform.position = point;
        source.pitch = Random.Range(0.93f, 1.07f);
        Play(source, flesh ? fleshImpacts : hardImpacts, impactVolume);
    }

    private static void Play(AudioSource source, AudioClip[] clips, float volume)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}