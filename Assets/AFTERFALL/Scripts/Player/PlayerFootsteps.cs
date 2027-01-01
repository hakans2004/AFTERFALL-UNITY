// PlayerFootsteps.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Plays a footstep when a lifted foot comes back down. It reads the foot bones
// of the final animated pose, so it works with blended clips and with new clips,
// and no clip has to be edited.
//
// There are no crouch clips: crouching uses the walk clips, quieter and lower.

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCrouch))]
[RequireComponent(typeof(Health))]
public class PlayerFootsteps : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;      // on the character model; found if empty

    [Header("Clips (tile)")]
    [SerializeField] private AudioClip[] walkClips;
    [SerializeField] private AudioClip[] runClips;

    [Header("Foot detection (metres above the floor level)")]
    [Tooltip("A foot must rise above this before it can make a new step.")]
    [SerializeField] private float liftHeight = 0.06f;
    [Tooltip("A lifted foot counts as landed below this. Keep it under Lift Height.")]
    [SerializeField] private float plantHeight = 0.035f;
    [Tooltip("Shortest time between two steps, in seconds. Stops double sounds.")]
    [SerializeField] private float minStepGap = 0.22f;

    [Header("Watch in Play mode (for tuning)")]
    [SerializeField] private float leftLift;
    [SerializeField] private float rightLift;

    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float walkVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float runVolume = 0.8f;
    [SerializeField, Range(0f, 1f)] private float crouchVolume = 0.2f;

    [Header("Pitch")]
    [Tooltip("Below 1 sounds lower and softer.")]
    [SerializeField] private float crouchPitch = 0.85f;
    [Tooltip("Random change on every step, so they do not sound identical.")]
    [SerializeField] private float pitchVariation = 0.06f;

    [Tooltip("Moving faster than this counts as running.")]
    [SerializeField] private float runSpeedThreshold = 3.5f;

    private CharacterController controller;
    private PlayerCrouch crouch;
    private Health health;
    private AudioSource source;

    private Transform leftFoot;
    private Transform rightFoot;
    private bool leftInAir;
    private bool rightInAir;

    // Height of a planted foot bone, measured from the player's position.
    // The bone is at the ankle, and it differs between clips, so we learn it.
    private float floorLevel = float.MaxValue;

    private float lastStepTime;
    private int lastIndex = -1;   // to avoid the same clip twice in a row

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        crouch = GetComponent<PlayerCrouch>();
        health = GetComponent<Health>();

        if (animator == null) animator = GetComponentInChildren<Animator>();

        // Humanoid rigs know which bones are the feet.
        if (animator != null && animator.isHuman)
        {
            leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
        }

        if (leftFoot == null || rightFoot == null)
        {
            Debug.LogWarning("PlayerFootsteps: no humanoid feet found.", this);
            enabled = false;
        }

        // Own speaker, so changing its pitch does not affect gun sounds.
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;        // 2D: our own feet are always close
    }

    // LateUpdate runs after the Animator has posed the bones for this frame.
    private void LateUpdate()
    {
        if (health.IsDead) return;

        float left = leftFoot.position.y - transform.position.y;
        float right = rightFoot.position.y - transform.position.y;

        // The floor level drops at once to the lowest foot, and rises slowly,
        // so a short moment with both feet in the air (running) does not move it.
        floorLevel = Mathf.Min(floorLevel + 0.1f * Time.deltaTime, Mathf.Min(left, right));

        leftLift = left - floorLevel;
        rightLift = right - floorLevel;

        // Both feet must be checked every frame, so call both before using them.
        bool leftLanded = HasLanded(leftLift, ref leftInAir);
        bool rightLanded = HasLanded(rightLift, ref rightInAir);

        if (leftLanded || rightLanded) Step();
    }

    // True only on the frame where a lifted foot reaches the floor.
    private bool HasLanded(float lift, ref bool inAir)
    {
        if (lift > liftHeight)
        {
            inAir = true;
        }
        else if (inAir && lift < plantHeight)
        {
            inAir = false;
            return true;
        }

        return false;
    }

    private void Step()
    {
        // Only movement along the ground makes a sound.
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;

        if (speed < 0.2f || !controller.isGrounded) return;
        if (Time.time - lastStepTime < minStepGap) return;

        lastStepTime = Time.time;

        if (crouch.IsCrouching) Play(walkClips, crouchVolume, crouchPitch);
        else if (speed > runSpeedThreshold) Play(runClips, runVolume, 1f);
        else Play(walkClips, walkVolume, 1f);
    }

    private void Play(AudioClip[] clips, float volume, float pitch)
    {
        if (clips == null || clips.Length == 0) return;

        int index = Random.Range(0, clips.Length);

        // If it is the same as last time, take the next one instead.
        if (index == lastIndex) index = (index + 1) % clips.Length;
        lastIndex = index;

        if (clips[index] == null) return;

        source.pitch = pitch + Random.Range(-pitchVariation, pitchVariation);
        source.PlayOneShot(clips[index], volume);
    }
}