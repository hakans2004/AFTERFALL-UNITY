// ZombieHitFeedback.cs
// Folder: Assets/Afterfall/Scripts/AI/
//
// Flashes the zombie red for a moment when it takes damage, so the player
// can tell that a swing connected. It only listens to Health, so no other
// script has to change.

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Health))]
public class ZombieHitFeedback : MonoBehaviour
{
    [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.25f);
    [SerializeField] private float flashDuration = 0.12f;    // seconds

    // "_BaseColor" is the colour property of URP's Lit shader.
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private Health health;
    private Renderer[] renderers;               // the visible meshes of the model
    private MaterialPropertyBlock tint;         // overrides a value without editing the material
    private Coroutine flashRoutine;
    private MaterialPropertyBlock normalTint;   // null = the material's own colour

    private void Awake()
    {
        health = GetComponent<Health>();
        renderers = GetComponentsInChildren<Renderer>();

        tint = new MaterialPropertyBlock();
        tint.SetColor(BaseColorId, flashColor);

        health.Damaged += Flash;
        health.Died += Flash;                   // the killing blow flashes too
    }

    private void OnDestroy()
    {
        health.Damaged -= Flash;
        health.Died -= Flash;
    }

    // Gives this zombie its own colour, kept after every red flash.
    public void SetNormalTint(Color color)
    {
        normalTint = new MaterialPropertyBlock();
        normalTint.SetColor(BaseColorId, color);
        SetTint(normalTint);
    }

    private void Flash()
    {
        // A new hit restarts the timer.
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    // A coroutine can pause partway and continue later.
    private IEnumerator FlashRoutine()
    {
        SetTint(tint);
        yield return new WaitForSeconds(flashDuration);
        SetTint(normalTint);                    // back to the normal look
        flashRoutine = null;
    }

    private void SetTint(MaterialPropertyBlock block)
    {
        foreach (Renderer meshRenderer in renderers)
        {
            meshRenderer.SetPropertyBlock(block);
        }
    }
}
