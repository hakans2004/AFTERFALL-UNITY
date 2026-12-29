// PlayerCrouch.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Crouching = a shorter CharacterController + a lower camera.
// It also prevents standing up when something is above the head.

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerCrouch : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTarget;

    [Header("Crouched size")]
    [SerializeField] private float crouchHeight = 1.2f;        // metres
    [SerializeField] private float crouchCameraHeight = 1.0f;  // metres above the feet
    [SerializeField] private float cameraMoveSpeed = 3f;       // metres per second

    [Header("Ceiling check")]
    [SerializeField] private LayerMask obstacleLayers = ~0;    // ~0 means "all layers"

    public bool IsCrouching { get; private set; }

    private CharacterController controller;
    private PlayerInputReader input;
    private float standingHeight;
    private float standingCameraHeight;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();

        // Remember the standing values that were set in the Inspector.
        standingHeight = controller.height;
        standingCameraHeight = cameraTarget.localPosition.y;
    }

    private void Update()
    {
        if (input.CrouchPressed)
        {
            if (IsCrouching)
            {
                TryStand();
            }
            else
            {
                SetCrouching(true);
            }
        }

        MoveCamera();
    }

    // Public so that movement can stand the player up when sprinting.
    public void TryStand()
    {
        if (IsCrouching && !IsCeilingBlocked())
        {
            SetCrouching(false);
        }
    }

    private void SetCrouching(bool crouching)
    {
        IsCrouching = crouching;

        float height = crouching ? crouchHeight : standingHeight;
        controller.height = height;

        // The pivot is at the feet, so the centre is always half the height.
        controller.center = new Vector3(0f, height * 0.5f, 0f);
    }

    // Is there anything in the space the head would move into?
    private bool IsCeilingBlocked()
    {
        float radius = controller.radius;
        Vector3 bottom = transform.position + Vector3.up * (crouchHeight - radius);
        Vector3 top = transform.position + Vector3.up * (standingHeight - radius);

        // Remove the player's own layer, otherwise we would detect ourselves.
        int mask = obstacleLayers & ~(1 << gameObject.layer);

        return Physics.CheckCapsule(bottom, top, radius * 0.95f, mask, QueryTriggerInteraction.Ignore);
    }

    // Glide the camera instead of snapping it.
    private void MoveCamera()
    {
        Vector3 position = cameraTarget.localPosition;
        float targetHeight = IsCrouching ? crouchCameraHeight : standingCameraHeight;

        position.y = Mathf.MoveTowards(position.y, targetHeight, cameraMoveSpeed * Time.deltaTime);
        cameraTarget.localPosition = position;
    }
}
