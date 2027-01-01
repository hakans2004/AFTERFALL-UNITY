// PlayerVoice.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// The player's own hurt and death sounds.

using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerVoice : MonoBehaviour
{
    [SerializeField] private AudioClip[] hurtSounds;
    [SerializeField] private AudioClip[] deathSounds;
    [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
    [Tooltip("Shortest time between two hurt sounds, in seconds.")]
    [SerializeField] private float hurtGap = 0.4f;

    private Health health;
    private AudioSource source;
    private float nextHurtTime;

    private void Awake()
    {
        health = GetComponent<Health>();

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;        // 2D: our own voice

        health.Damaged += PlayHurt;
        health.Died += PlayDeath;
    }

    private void OnDestroy()
    {
        health.Damaged -= PlayHurt;
        health.Died -= PlayDeath;
    }

    private void PlayHurt()
    {
        // Hunger and thirst damage has no push and happens constantly: stay quiet.
        if (health.LastHitPush == Vector3.zero || Time.time < nextHurtTime) return;

        nextHurtTime = Time.time + hurtGap;
        Play(hurtSounds);
    }

    private void PlayDeath()
    {
        source.Stop();                   // no hurt sound under the death sound
        Play(deathSounds);
    }

    private void Play(AudioClip[] clips)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) source.PlayOneShot(clip, volume);
    }
}