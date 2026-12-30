// Ragdoll.cs
// Folder: Assets/Afterfall/Scripts/Common/
//
// While alive, the Animator poses the bones and their physics is switched off.
// On death the Animator stops and physics takes over.
// The bone Rigidbodies, colliders and joints come from Unity's Ragdoll Wizard.

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class Ragdoll : MonoBehaviour
{
    private const string LayerName = "Ragdoll";

    private Health health;
    private Animator animator;
    private readonly List<Rigidbody> bones = new List<Rigidbody>();
    private readonly List<Collider> boneColliders = new List<Collider>();

    private void Awake()
    {
        health = GetComponent<Health>();
        animator = GetComponentInChildren<Animator>();

        foreach (Rigidbody bone in GetComponentsInChildren<Rigidbody>())
        {
            // Only the bones, never a Rigidbody on the character's root.
            if (bone.gameObject == gameObject) continue;

            bones.Add(bone);
            boneColliders.AddRange(bone.GetComponents<Collider>());
        }

        if (bones.Count == 0)
        {
            Debug.LogWarning(name + ": no ragdoll bones. Run the Ragdoll Wizard.", this);
        }

        SetPhysics(false);
        health.Died += Fall;
    }

    private void OnDestroy()
    {
        health.Died -= Fall;
    }

    private void Fall()
    {
        if (bones.Count == 0) return;       // the death animation is used instead

        // The bones keep their current pose, so the fall starts from there.
        animator.enabled = false;
        SetPhysics(true);

        // A limp body can leave its original bounds; keep drawing it.
        foreach (var skin in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            skin.updateWhenOffscreen = true;
        }

        PushNearestBone(health.LastHitPoint, health.LastHitPush);
    }

    private void SetPhysics(bool active)
    {
        int layer = LayerMask.NameToLayer(LayerName);      // -1 if it does not exist

        foreach (Collider boneCollider in boneColliders)
        {
            boneCollider.enabled = active;
            if (active && layer >= 0) boneCollider.gameObject.layer = layer;
        }

        foreach (Rigidbody bone in bones)
        {
            // Kinematic = moved by the animation, not by forces.
            bone.isKinematic = !active;
        }
    }

    private void PushNearestBone(Vector3 point, Vector3 push)
    {
        Rigidbody nearest = bones[0];

        foreach (Rigidbody bone in bones)
        {
            // sqrMagnitude is enough for comparing and cheaper than distance.
            if ((bone.worldCenterOfMass - point).sqrMagnitude
                < (nearest.worldCenterOfMass - point).sqrMagnitude)
            {
                nearest = bone;
            }
        }

        // Impulse = one instant kick.
        nearest.AddForceAtPosition(push, point, ForceMode.Impulse);
    }
}
