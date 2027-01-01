// ZombieVoice.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// Plays the zombie's sounds in 3D, so the player can hear where it is.
// The clips come from the ZombieSounds asset of its type.
// ZombieAI adds this component by itself.

using UnityEngine;

[RequireComponent(typeof(ZombieAI))]
[RequireComponent(typeof(Health))]
public class ZombieVoice : MonoBehaviour
{
    private const float AlertCooldown = 8f;   // stops repeated screams near cover

    private ZombieAI ai;
    private Health health;

    private AudioSource voice;      // one mouth: a new sound replaces the old one
    private AudioSource chase;      // the looping chase sound

    private float idleTimer;
    private float nextAlertTime;

    // Read each time, because the spawner sets the type after Awake.
    private ZombieSounds Sounds => ai.Type != null ? ai.Type.Sounds : null;
    private float Pitch => ai.Type != null ? ai.Type.VoicePitch : 1f;

    private void Awake()
    {
        ai = GetComponent<ZombieAI>();
        health = GetComponent<Health>();

        voice = CreateSource();
        chase = CreateSource();
        chase.loop = true;

        // A random first wait, so a group does not groan all at once.
        idleTimer = Random.Range(0f, 8f);

        ai.Alerted += PlayAlert;
        ai.Attacked += PlayAttack;
        health.Damaged += PlayHurt;
        health.Died += PlayDeath;
    }

    private void OnDestroy()
    {
        ai.Alerted -= PlayAlert;
        ai.Attacked -= PlayAttack;
        health.Damaged -= PlayHurt;
        health.Died -= PlayDeath;
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;                          // fully 3D
        source.rolloffMode = AudioRolloffMode.Linear;      // fades evenly with distance
        source.dopplerLevel = 0f;                          // no pitch bending when moving
        return source;
    }

    private void Update()
    {
        ZombieSounds sounds = Sounds;
        if (sounds == null || health.IsDead) return;

        UpdateChaseLoop(sounds);

        if (ai.IsChasing) return;

        idleTimer -= Time.deltaTime;
        if (idleTimer > 0f) return;

        idleTimer = Random.Range(sounds.MinIdleGap, sounds.MaxIdleGap);
        if (!voice.isPlaying) Play(sounds.Idle);
    }

    private void UpdateChaseLoop(ZombieSounds sounds)
    {
        if (!ai.IsChasing || sounds.ChaseLoop == null)
        {
            if (chase.isPlaying) chase.Stop();
            return;
        }

        if (chase.isPlaying) return;

        Prepare(chase, sounds);
        chase.clip = sounds.ChaseLoop;
        chase.volume = sounds.ChaseVolume;
        chase.pitch = Pitch;
        chase.time = Random.Range(0f, chase.clip.length * 0.9f);   // not in unison
        chase.Play();
    }

    private void PlayAlert()
    {
        if (Sounds == null || Time.time < nextAlertTime) return;

        nextAlertTime = Time.time + AlertCooldown;
        Play(Sounds.Alert);
    }

    private void PlayAttack()
    {
        if (Sounds != null) Play(Sounds.Attack);
    }

    private void PlayHurt()
    {
        if (Sounds != null) Play(Sounds.Hurt);
    }

    private void PlayDeath()
    {
        chase.Stop();
        if (Sounds == null) return;

        // A headshot reports the middle of the head as the hit point.
        bool headshot = TryGetComponent(out HeadHitbox head) &&
                        Vector3.Distance(health.LastHitPoint, head.Center) < 0.02f;

        bool hasHeadshotClips = Sounds.HeadshotDeath != null && Sounds.HeadshotDeath.Length > 0;

        Play(headshot && hasHeadshotClips ? Sounds.HeadshotDeath : Sounds.Death);
    }

    private void Prepare(AudioSource source, ZombieSounds sounds)
    {
        source.minDistance = sounds.FullVolumeDistance;
        source.maxDistance = sounds.SilentDistance;
    }

    private void Play(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip == null) return;

        Prepare(voice, Sounds);
        voice.clip = clip;
        voice.volume = Sounds.VoiceVolume;
        voice.pitch = Pitch * Random.Range(0.95f, 1.05f);
        voice.Play();                 // cuts off whatever the mouth was doing
    }
}