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
            // Ignore falling: only movement along the ground makes footsteps.
            Vector3 velocity = controller.velocity;
            velocity.y = 0f;
            float speed = velocity.magnitude;

            if (speed < 0.2f) return 0f;
            if (crouch.IsCrouching) return crouchRadius;

            return speed > sprintSpeedThreshold ? sprintRadius : walkRadius;
        }
    }
}
