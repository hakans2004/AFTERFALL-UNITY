// PlayerFirearmAudio.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// Plays the sounds of the gun in hand. The clips live in each gun's
// FirearmData asset, so a new gun needs no new code.
// PlayerFirearm adds this script by itself.

using UnityEngine;

[RequireComponent(typeof(PlayerFirearm))]
[RequireComponent(typeof(PlayerEquipment))]
public class PlayerFirearmAudio : MonoBehaviour
{
    private PlayerFirearm firearm;
    private PlayerEquipment equipment;

    // Two speakers: stopping a reload must not cut off a gunshot.
    private AudioSource shotSource;
    private AudioSource handlingSource;       // click and reload

    private FirearmData reloadingGun;         // null = no reload to follow
    private int nextPart;                     // which reload sound comes next
    private int lastShot = -1;                // to avoid the same shot twice

    private void Awake()
    {
        firearm = GetComponent<PlayerFirearm>();
        equipment = GetComponent<PlayerEquipment>();

        shotSource = CreateSource();
        handlingSource = CreateSource();

        firearm.Fired += PlayShot;
        firearm.DryFired += PlayEmpty;
        firearm.ReloadStarted += BeginReload;
    }

    private void OnDestroy()
    {
        firearm.Fired -= PlayShot;
        firearm.DryFired -= PlayEmpty;
        firearm.ReloadStarted -= BeginReload;
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;             // 2D: our own gun is always close
        return source;
    }

    private void PlayShot()
    {
        FirearmData gun = equipment.Firearm;
        if (gun == null) return;

        // A tiny change in pitch makes repeated shots sound less alike.
        shotSource.pitch = Random.Range(0.96f, 1.04f);

        AudioClip[] clips = gun.FireSounds;
        if (clips == null || clips.Length == 0) return;

        int index = Random.Range(0, clips.Length);

        // If it is the same as last time, take the next one instead.
        if (index == lastShot) index = (index + 1) % clips.Length;
        lastShot = index;

        // PlayOneShot lets a new shot overlap the tail of the one before.
        if (clips[index] != null) shotSource.PlayOneShot(clips[index], gun.FireVolume);
    }

    private void PlayEmpty()
    {
        FirearmData gun = equipment.Firearm;
        if (gun == null) return;

        AudioClip[] clips = gun.EmptySounds;
        if (clips == null || clips.Length == 0) return;

        AudioClip clip = clips[Random.Range(0, clips.Length)];
        if (clip != null) handlingSource.PlayOneShot(clip, gun.HandlingVolume);
    }

    private void BeginReload()
    {
        reloadingGun = equipment.Firearm;
        nextPart = 0;
    }

    // LateUpdate runs after PlayerFirearm's Update, so the progress is current.
    private void LateUpdate()
    {
        if (reloadingGun == null) return;

        // Cancelled by switching weapons or dying: go quiet.
        bool switched = equipment.Firearm != reloadingGun;
        bool cancelled = !firearm.IsReloading && firearm.ReloadProgress < 1f;

        if (switched || cancelled || !firearm.enabled)
        {
            handlingSource.Stop();
            reloadingGun = null;
            return;
        }

        ReloadSound[] parts = reloadingGun.ReloadSounds;

        // "while", because a slow frame can pass two parts at once.
        while (parts != null && nextPart < parts.Length &&
               firearm.ReloadProgress >= parts[nextPart].time)
        {
            AudioClip clip = parts[nextPart].clip;
            if (clip != null) handlingSource.PlayOneShot(clip, reloadingGun.HandlingVolume);
            nextPart++;
        }

        // Finished: let the last sound ring out.
        if (!firearm.IsReloading) reloadingGun = null;
    }
}