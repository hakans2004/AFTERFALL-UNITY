// BloodEffects.cs
// Folder: Assets/Afterfall/Scripts/Common/
//
// Spray and floor stains whenever a character is hit. Built from small
// shapes in code, so it needs no art yet. Added automatically to zombies
// and the player.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(Health))]
public class BloodEffects : MonoBehaviour
{
    [SerializeField] private int drops = 14;               // per hit
    [SerializeField] private float dropSize = 0.035f;      // metres
    [SerializeField] private float spraySpeed = 2.5f;
    [SerializeField] private float stainSize = 0.35f;
    [SerializeField] private Color color = new Color(0.25f, 0.01f, 0.01f);

    private const int MaxStains = 60;                      // oldest is reused
    private const float StainLifetime = 30f;

    // Shared by every character, so there is one particle system in the scene.
    private static ParticleSystem spray;
    private static Material material;
    private static readonly Queue<GameObject> stains = new Queue<GameObject>();

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        health.Damaged += Bleed;
        health.Died += Bleed;
    }

    private void OnDestroy()
    {
        health.Damaged -= Bleed;
        health.Died -= Bleed;
    }

    private void Bleed()
    {
        // No direction means no wound (hunger, thirst).
        if (health.LastHitPush == Vector3.zero) return;

        CreateShared();

        // Weapon hits land on the body capsule; move the wound toward the body.
        Vector3 point = health.LastHitPoint;
        Vector3 middle = new Vector3(transform.position.x, point.y, transform.position.z);
        point = Vector3.Lerp(point, middle, 0.4f);

        // A headshot is much messier.
        bool headshot = TryGetComponent(out HeadHitbox head)
            && (health.LastHitPoint - head.Center).sqrMagnitude < 0.04f;
        int amount = headshot ? drops * 3 : drops;

        Vector3 direction = health.LastHitPush.normalized;

        for (int i = 0; i < amount; i++)
        {
            var drop = new ParticleSystem.EmitParams
            {
                position = point,
                velocity = (direction + Random.insideUnitSphere * 0.8f)
                    * spraySpeed * Random.Range(0.4f, 1.2f),
                startSize = dropSize * Random.Range(0.5f, 1.5f),
                startLifetime = Random.Range(0.25f, 0.6f)
            };
            spray.Emit(drop, 1);
        }

        LeaveStain(point + direction * 0.4f, health.IsDead ? stainSize * 2f : stainSize);
    }

    // A flat dark disc on whatever is below the point.
    private void LeaveStain(Vector3 from, float size)
    {
        // Every hit of the ray, so that we can skip characters.
        RaycastHit[] hits = Physics.RaycastAll(from, Vector3.down, 4f, ~0,
            QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            // Stains go on the world only: not on characters or loose bones.
            if (hit.collider.GetComponentInParent<Health>() != null) continue;

            GameObject stain = NextStain();
            stain.transform.position = hit.point + hit.normal * 0.005f;
            stain.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            float width = size * Random.Range(0.6f, 1.3f);
            stain.transform.localScale = new Vector3(width, 0.002f, width * Random.Range(0.6f, 1f));

            stains.Enqueue(stain);
            Destroy(stain, StainLifetime);
            return;
        }
    }

    private GameObject NextStain()
    {
        // Reuse the oldest once the limit is reached.
        while (stains.Count >= MaxStains)
        {
            GameObject old = stains.Dequeue();
            if (old != null) Destroy(old);
        }

        var stain = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stain.name = "Blood Stain";
        Destroy(stain.GetComponent<Collider>());

        var meshRenderer = stain.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        return stain;
    }

    private void CreateShared()
    {
        if (material == null)
        {
            // The pipeline's own default shader (URP Lit) is always available.
            material = new Material(GraphicsSettings.currentRenderPipeline.defaultShader);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.3f);
        }

        // Unity objects become "null" when a scene reloads, so this rebuilds them.
        if (spray != null) return;

        stains.Clear();

        var sprayObject = new GameObject("Blood Spray");
        spray = sprayObject.AddComponent<ParticleSystem>();
        spray.Stop();

        ParticleSystem.MainModule main = spray.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 1f;
        main.maxParticles = 500;
        main.playOnAwake = false;

        // Particles only appear when we call Emit.
        ParticleSystem.EmissionModule emission = spray.emission;
        emission.enabled = false;
        ParticleSystem.ShapeModule shape = spray.shape;
        shape.enabled = false;

        var particleRenderer = sprayObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Mesh;
        particleRenderer.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        particleRenderer.sharedMaterial = material;

        spray.Play();
    }
}
