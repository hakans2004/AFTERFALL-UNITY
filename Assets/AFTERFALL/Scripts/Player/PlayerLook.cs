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

    [Header("Aiming")]
    [SerializeField] private float aimSensitivity = 0.6f;     // 1 = same as normal

    [Header("Recoil")]
    [SerializeField, Range(0f, 1f)] private float recoilReturn = 0.9f;  // share of the kick undone
    [SerializeField] private float recoilReturnSpeed = 3f;              // higher = faster

    // How far the view still has to travel back, in degrees.
    private float pitchToReturn;
    private float yawToReturn;

    private PlayerFirearm firearm;
    private PlayerInputReader input;
    private float pitch;                                      // up / down angle

    // Left / right angle. PlayerMovement reads it, only this script changes it.
    public float Yaw { get; private set; }

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        firearm = GetComponent<PlayerFirearm>();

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

        // Slower camera while aiming makes small corrections easier.
        if (firearm != null && firearm.IsAiming)
        {
            look *= aimSensitivity;
        }

        // If you pull the aim down yourself, less is left to return.
        // Without this the view would end up below where you started.
        pitchToReturn = Mathf.Max(0f, pitchToReturn - Mathf.Max(0f, -look.y));

        // Move a part of the remaining way each frame: quick at first, then
        // gentle. Exp makes it behave the same at any frame rate.
        float share = 1f - Mathf.Exp(-recoilReturnSpeed * Time.deltaTime);
        float pitchStep = pitchToReturn * share;
        float yawStep = yawToReturn * share;
        pitchToReturn -= pitchStep;
        yawToReturn -= yawStep;

        Yaw = Mathf.Repeat(Yaw + look.x - yawStep, 360f);
        pitch = Mathf.Clamp(pitch - look.y + pitchStep, minPitch, maxPitch);

        // ".rotation" is in world space, so the body turning does not affect it.
        cameraTarget.rotation = Quaternion.Euler(pitch, Yaw, 0f);
    }

    // Moves the view a little without input: weapon sway and sideways recoil.
    public void Nudge(float yawDegrees, float pitchDegrees)
    {
        Yaw = Mathf.Repeat(Yaw + yawDegrees, 360f);
        pitch = Mathf.Clamp(pitch + pitchDegrees, minPitch, maxPitch);
    }

    // Kicks the view up (and a little sideways) after a shot, then Update
    // brings it back slowly. A negative pitch looks up.
    public void AddRecoil(float upDegrees, float sideDegrees)
    {
        pitch = Mathf.Clamp(pitch - upDegrees, minPitch, maxPitch);
        Yaw = Mathf.Repeat(Yaw + sideDegrees, 360f);

        pitchToReturn += upDegrees * recoilReturn;
        yawToReturn += sideDegrees * recoilReturn;
    }
}