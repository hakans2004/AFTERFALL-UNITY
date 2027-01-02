// PlayerMovement.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Camera-relative walking and sprinting with a CharacterController.
// A CharacterController handles slopes, steps and walls for us,
// but it does NOT apply gravity, so we do that here.

using UnityEngine;

// [RequireComponent] adds these automatically when this script is added.
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerLook))]
[RequireComponent(typeof(PlayerStamina))]
[RequireComponent(typeof(PlayerCrouch))]
[RequireComponent(typeof(PlayerMelee))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed (metres per second)")]
    [SerializeField] private float walkSpeed = 2.2f;
    [SerializeField] private float sprintSpeed = 5f;
    [SerializeField] private float crouchSpeed = 1.2f;
    [SerializeField] private float attackMoveSpeed = 0.9f;    // while swinging
    [SerializeField] private float aimSpeed = 1.3f;           // while aiming the pistol

    [Tooltip("Extra speed when moving diagonally while standing. 1 = none, 1.2 = 20% faster.")]
    [SerializeField] private float diagonalBoost = 1.2f;

    [Header("Stamina")]
    [SerializeField] private float sprintCostPerSecond = 20f;

    [Header("Feel")]
    [SerializeField] private float acceleration = 12f;        // lower = heavier
    [SerializeField] private float turnSpeed = 540f;          // degrees per second

    [Header("Gravity")]
    [SerializeField] private float gravity = -20f;            // stronger than real, feels less floaty
    [SerializeField] private float groundStickForce = -2f;    // keeps us down on slopes

    private CharacterController controller;
    private PlayerInputReader input;
    private PlayerLook look;
    private PlayerStamina stamina;
    private PlayerCrouch crouch;
    private PlayerMelee melee;
    private PlayerFirearm firearm;
    private PlayerHurtFeedback hurt;
    private PlayerItemUse itemUse;

    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    private void Awake()
    {
        // Cache components once. GetComponent every frame would be wasteful.
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
        look = GetComponent<PlayerLook>();
        stamina = GetComponent<PlayerStamina>();
        crouch = GetComponent<PlayerCrouch>();
        melee = GetComponent<PlayerMelee>();
        firearm = GetComponent<PlayerFirearm>();
    }

    private void Start()
    {
        // Both are added by other scripts in Awake.
        hurt = GetComponent<PlayerHurtFeedback>();
        itemUse = GetComponent<PlayerItemUse>();
    }

    private void Update()
    {
        // Clamp so that diagonal movement is not faster than straight movement.
        Vector2 moveInput = Vector2.ClampMagnitude(input.Move, 1f);

        // "Forward" means where the camera looks, ignoring up / down.
        Quaternion cameraYaw = Quaternion.Euler(0f, look.Yaw, 0f);
        Vector3 direction = cameraYaw * new Vector3(moveInput.x, 0f, moveInput.y);

        bool isAiming = firearm != null && firearm.IsAiming;

        bool isUsingItem = itemUse != null && itemUse.IsUsing;

        // Sprint only when moving mostly forward and not exhausted.
        bool wantsToSprint = input.IsSprintHeld && moveInput.y > 0.5f && !stamina.IsExhausted
            && !melee.IsAttacking && !isAiming && !isUsingItem;

        // Sprinting stands the player up, if there is room.
        if (wantsToSprint)
        {
            crouch.TryStand();
        }

        bool isSprinting = wantsToSprint && !crouch.IsCrouching;
        float speed = crouch.IsCrouching ? crouchSpeed : walkSpeed;

        if (isSprinting)
        {
            speed = sprintSpeed;
            stamina.Use(sprintCostPerSecond * Time.deltaTime);
        }

        // Diagonal movement looks slower than it is, so give it a little extra.
        // |x * y| * 2 is 0 when moving straight and 1 at a full 45 degree diagonal.
        // It is applied after the aim limit below, so aiming diagonally gets it too.
        float diagonalAmount = Mathf.Clamp01(Mathf.Abs(moveInput.x * moveInput.y) * 2f);
        float boost = crouch.IsCrouching || isSprinting
            ? 1f
            : Mathf.Lerp(1f, diagonalBoost, diagonalAmount);

        // Aiming is slow and careful.
        if (isAiming)
        {
            speed = Mathf.Min(speed, aimSpeed);
        }

        speed *= boost;

        // Slow while eating, drinking or bandaging.
        if (isUsingItem)
        {
            speed = Mathf.Min(speed, itemUse.MoveSpeed);
        }

        // A flinch after being hit.
        if (hurt != null)
        {
            speed *= hurt.SpeedFactor;
        }

        // A swing slows the player down, which gives it weight.
        if (melee.IsAttacking)
        {
            speed = attackMoveSpeed;
        }

        // Approach the target speed gradually to give the character some weight.
        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity, direction * speed, acceleration * Time.deltaTime);

        // While moving, turn the body toward the camera (over-the-shoulder style).
        // While standing still, the camera can orbit around the character.
        // A swing also turns the body, so attacks go where the camera looks.
        if (moveInput.sqrMagnitude > 0.01f || melee.IsAttacking || isAiming)
        {
            // While sprinting, the body faces where it runs, so the forward
            // run clip also fits diagonal sprinting. Atan2 turns the input
            // into an angle: 0 = forward, 45 = forward right.
            Quaternion bodyRotation = cameraYaw;

            if (isSprinting)
            {
                float angle = Mathf.Atan2(moveInput.x, moveInput.y) * Mathf.Rad2Deg;
                bodyRotation = cameraYaw * Quaternion.Euler(0f, angle, 0f);
            }

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, bodyRotation, turnSpeed * Time.deltaTime);
        }

        // Do not let falling speed build up while standing on the ground.
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundStickForce;
        }

        verticalVelocity += gravity * Time.deltaTime;

        // One Move call per frame keeps isGrounded reliable.
        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}