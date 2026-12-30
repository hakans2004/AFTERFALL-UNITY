// PlayerAimCamera.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Moves the Cinemachine camera closer over the shoulder while aiming.
// The normal values are read from the camera, so they stay as you set them.

using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(PlayerFirearm))]
public class PlayerAimCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CinemachineCamera shoulderCamera;

    [Header("While aiming")]
    [SerializeField] private float aimFieldOfView = 45f;   // smaller = more zoom
    [SerializeField] private float aimDistance = 1.5f;     // metres behind
    [SerializeField] private float aimShoulderX = 0.6f;    // metres to the side
    [SerializeField] private float blendSpeed = 6f;        // higher = faster

    private PlayerFirearm firearm;
    private CinemachineThirdPersonFollow follow;

    private float normalFieldOfView;
    private float normalDistance;
    private float normalShoulderX;
    private float blend;                                   // 0 = normal, 1 = aiming

    private void Awake()
    {
        firearm = GetComponent<PlayerFirearm>();
        follow = shoulderCamera.GetComponent<CinemachineThirdPersonFollow>();

        normalFieldOfView = shoulderCamera.Lens.FieldOfView;
        normalDistance = follow.CameraDistance;
        normalShoulderX = follow.ShoulderOffset.x;
    }

    private void Update()
    {
        float target = firearm.IsAiming ? 1f : 0f;
        blend = Mathf.MoveTowards(blend, target, blendSpeed * Time.deltaTime);

        // Lerp = a value part of the way between two values.
        shoulderCamera.Lens.FieldOfView = Mathf.Lerp(normalFieldOfView, aimFieldOfView, blend);
        follow.CameraDistance = Mathf.Lerp(normalDistance, aimDistance, blend);

        Vector3 offset = follow.ShoulderOffset;
        offset.x = Mathf.Lerp(normalShoulderX, aimShoulderX, blend);
        follow.ShoulderOffset = offset;
    }
}
