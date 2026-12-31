// CombatFeedback.cs
// Folder: Assets/Afterfall/Scripts/Combat/
//
// Screen shake and hitstop. It only LISTENS to the weapons; the strengths
// come from each weapon asset. PlayerEquipment adds this by itself.

using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CombatFeedback : MonoBehaviour
{
    [Header("Overall strength (0 = off)")]
    [SerializeField, Range(0f, 2f)] private float shakeStrength = 1f;
    [SerializeField, Range(0f, 2f)] private float hitStopStrength = 1f;

    private PlayerEquipment equipment;
    private PlayerFirearm firearm;
    private PlayerMelee melee;

    private float shakeAmount;
    private float shakeTime;
    private float shakeLeft;
    private bool isStopped;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        firearm = GetComponent<PlayerFirearm>();
        melee = GetComponent<PlayerMelee>();
    }

    private void OnEnable()
    {
        firearm.Fired += OnFired;
        firearm.TargetHit += OnGunHit;
        melee.TargetHit += OnMeleeHit;

        // Called after Cinemachine has placed the camera, so shake is not overwritten.
        CinemachineCore.CameraUpdatedEvent.AddListener(ApplyShake);
    }

    private void OnDisable()
    {
        firearm.Fired -= OnFired;
        firearm.TargetHit -= OnGunHit;
        melee.TargetHit -= OnMeleeHit;
        CinemachineCore.CameraUpdatedEvent.RemoveListener(ApplyShake);

        // Never leave the game frozen.
        if (isStopped) Time.timeScale = 1f;
        isStopped = false;
    }

    private void OnFired()
    {
        WeaponFeedback feel = equipment.Firearm.Feedback;
        Shake(feel.fireShake, feel.shakeTime);
    }

    private void OnGunHit(bool killed) => Impact(equipment.Firearm.Feedback, killed);

    private void OnMeleeHit(bool killed) => Impact(melee.SwungWeapon.Feedback, killed);

    private void Impact(WeaponFeedback feel, bool killed)
    {
        Shake(killed ? feel.hitShake * 1.5f : feel.hitShake, feel.shakeTime);

        Freeze(killed ? feel.killStop : feel.hitStop);
    }

    // Also used when the player is the one being hit.
    public void Freeze(float seconds)
    {
        float stop = seconds * hitStopStrength;
        if (stop > 0f && !isStopped && isActiveAndEnabled) StartCoroutine(HitStop(stop));
    }

    // Time almost stands still for a moment, which gives the hit its weight.
    private IEnumerator HitStop(float seconds)
    {
        isStopped = true;
        Time.timeScale = 0.05f;

        // "Realtime" ignores the slowed time scale.
        yield return new WaitForSecondsRealtime(seconds);

        Time.timeScale = 1f;
        isStopped = false;
    }

    public void Shake(float degrees, float seconds)
    {
        float wanted = degrees * shakeStrength;

        // A weak shake does not cut off a strong one that is still running.
        float current = shakeLeft > 0f ? shakeAmount * shakeLeft / shakeTime : 0f;
        if (wanted < current || seconds <= 0f) return;

        shakeAmount = wanted;
        shakeTime = seconds;
        shakeLeft = seconds;
    }

    private void Update()
    {
        // Unscaled, so the shake keeps moving during a hitstop.
        shakeLeft -= Time.unscaledDeltaTime;
    }

    private void ApplyShake(CinemachineBrain brain)
    {
        if (shakeLeft <= 0f) return;

        float fade = shakeAmount * (shakeLeft / shakeTime);     // dies out
        float time = Time.unscaledTime * 25f;                   // how fast it rattles

        float x = (Mathf.PerlinNoise(time, 0.3f) - 0.5f) * 2f * fade;
        float y = (Mathf.PerlinNoise(0.7f, time) - 0.5f) * 2f * fade;

        brain.OutputCamera.transform.rotation *= Quaternion.Euler(x, y, 0f);
    }
}
