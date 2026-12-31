// HeadHitbox.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// An invisible ball around the head bone. It is plain maths, not a collider,
// so it needs no layers and follows the head through every animation.
// ZombieAI adds this component by itself.

using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class HeadHitbox : MonoBehaviour
{
    [SerializeField] private float radius = 0.16f;       // metres
    [SerializeField] private float heightOffset = 0.09f; // from the neck joint to mid-head

    // Every head in the scene, so a shot can check them all.
    public static readonly List<HeadHitbox> All = new List<HeadHitbox>();

    public Health Health { get; private set; }
    public Vector3 Center => head.position + head.up * heightOffset;

    private Transform head;

    private void Awake()
    {
        Health = GetComponent<Health>();

        // Mixamo names the bone "mixamorig:Head".
        foreach (Transform bone in GetComponentsInChildren<Transform>())
        {
            if (bone.name.EndsWith("Head")) { head = bone; break; }
        }

        if (head == null) Debug.LogWarning(name + ": no head bone found.", this);
    }

    private void OnEnable() => All.Add(this);
    private void OnDisable() => All.Remove(this);

    // Does the ray pass through the ball? "distance" = how far along the ray.
    public bool IsHitBy(Ray ray, out float distance)
    {
        distance = 0f;
        if (head == null || Health.IsDead) return false;

        // The point on the ray closest to the middle of the head.
        distance = Vector3.Dot(Center - ray.origin, ray.direction);
        if (distance < 0f) return false;              // behind the shooter

        return (ray.GetPoint(distance) - Center).sqrMagnitude <= radius * radius;
    }

    // Select a zombie in the Scene view to see the ball.
    private void OnDrawGizmosSelected()
    {
        if (head == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(Center, radius);
    }
}
