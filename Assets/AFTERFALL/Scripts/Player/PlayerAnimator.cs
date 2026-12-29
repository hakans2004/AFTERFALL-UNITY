// PlayerAnimator.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Tells the Animator how the character is moving, so it can pick the right clip.
// It only READS movement. PlayerMovement stays unchanged and does not know
// that animations exist.

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerCrouch))]
[RequireComponent(typeof(PlayerMelee))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;       // on the character model (child object)

    [Header("Smoothing")]
    [SerializeField] private float dampTime = 0.1f;   // seconds, higher = softer blending

    // Animator parameters can be found by name or by number (hash).
    // Turning the name into a number once is faster than sending text every frame.
    private static readonly int MoveXId = Animator.StringToHash("MoveX");
    private static readonly int MoveYId = Animator.StringToHash("MoveY");
    private static readonly int IsCrouchingId = Animator.StringToHash("IsCrouching");
    private static readonly int AttackId = Animator.StringToHash("Attack");

    private CharacterController controller;
    private PlayerCrouch crouch;
    private PlayerMelee melee;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        crouch = GetComponent<PlayerCrouch>();
        melee = GetComponent<PlayerMelee>();
        melee.Attacked += PlayAttack;

        // Our code moves the player, so the animation must not move it too.
        animator.applyRootMotion = false;
    }

    private void OnDestroy()
    {
        melee.Attacked -= PlayAttack;
    }

    private void PlayAttack() => animator.SetTrigger(AttackId);

    // LateUpdate runs after every Update, so the player has already moved.
    private void LateUpdate()
    {
        // controller.velocity is in world directions (north, east...).
        // Convert it to the character's own directions (right, forward).
        Vector3 localVelocity = transform.InverseTransformDirection(controller.velocity);

        // Values are in metres per second: x = sideways, z = forward / back.
        animator.SetFloat(MoveXId, localVelocity.x, dampTime, Time.deltaTime);
        animator.SetFloat(MoveYId, localVelocity.z, dampTime, Time.deltaTime);
        animator.SetBool(IsCrouchingId, crouch.IsCrouching);
    }
}
