// PlayerLook.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Turns mouse / stick input into a rotation of "CameraTarget".
// Cinemachine follows that target, so rotating it rotates the camera.

using UnityEngine;

// Run AFTER PlayerMovement (which has the default order, 0).
// Movement may rotate the body, and CameraTarget is a child of the body,
// so we set the camera rotation last.
[DefaultExecutionOrder(10)]
[RequireComponent(typeof(PlayerInputReader))]
public class PlayerLook : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTarget;

    [Header("Sensitivity")]
    [SerializeField] private float mouseSensitivity = 0.1f;   // degrees per pixel
    [SerializeField] private float stickSensitivity = 150f;   // degrees per second

    [Header("Vertical limits (degrees)")]
    [SerializeField] private float minPitch = -60f;           // looking up
    [SerializeField] private float maxPitch = 70f;            // looking down

    private PlayerInputReader input;
    private float pitch;                                      // up / down angle

    // Left / right angle. PlayerMovement reads it, only this script changes it.
    public float Yaw { get; private set; }

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();

        // Start by looking where the player already faces.
        Yaw = transform.eulerAngles.y;
    }

    private void Start()
    {
        // Hide the cursor and keep it in the middle of the window.
        // In the Editor, press Escape to get it back.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Mouse delta is already "amount moved this frame", so no deltaTime.
        Vector2 look = input.MouseLook * mouseSensitivity;

        // A stick is a speed, so it must be multiplied by deltaTime.
        look += input.StickLook * (stickSensitivity * Time.deltaTime);

        Yaw = Mathf.Repeat(Yaw + look.x, 360f);
        pitch = Mathf.Clamp(pitch - look.y, minPitch, maxPitch);

        // ".rotation" is in world space, so the body turning does not affect it.
        cameraTarget.rotation = Quaternion.Euler(pitch, Yaw, 0f);
    }
}
