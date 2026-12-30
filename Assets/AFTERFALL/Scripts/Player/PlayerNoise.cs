// PlayerNoise.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// How far away can the player be HEARD right now?
// Standing still is silent, crouching is quiet, sprinting is loud.

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCrouch))]
public class PlayerNoise : MonoBehaviour
{
    [Header("Hearing distance (metres)")]
    [SerializeField] private float crouchRadius = 2f;
    [SerializeField] private float walkRadius = 6f;
    [SerializeField] private float sprintRadius = 15f;

    [Tooltip("Moving faster than this counts as sprinting.")]
    [SerializeField] private float sprintSpeedThreshold = 3.5f;

    private CharacterController controller;
    private PlayerCrouch crouch;

    // A short loud noise, such as a gunshot.
    private float burstRadius;
    private float burstEndTime;

    // Makes the player audible within "radius" metres for "duration" seconds.
    public void MakeNoise(float radius, float duration)
    {
        burstRadius = radius;
        burstEndTime = Time.time + duration;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        crouch = GetComponent<PlayerCrouch>();
    }

    // A property calculated only when a zombie asks for it.
    public float Radius
    {
        get
        {
            // Normal footstep noise.
            float footsteps = FootstepRadius();

            // The louder of the two wins.
            return Time.time < burstEndTime ? Mathf.Max(burstRadius, footsteps) : footsteps;
        }
    }

    private float FootstepRadius()
    {
        // Ignore falling: only movement along the ground makes footsteps.
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;

        if (speed < 0.2f) return 0f;
        if (crouch.IsCrouching) return crouchRadius;

        return speed > sprintSpeedThreshold ? sprintRadius : walkRadius;
    }
}
