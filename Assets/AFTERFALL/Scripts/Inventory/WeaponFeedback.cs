// WeaponFeedback.cs
// Folder: Assets/Afterfall/Scripts/Inventory/
//
// How strong one weapon FEELS. Each weapon asset has its own copy, shown
// as a foldout in the Inspector.

using UnityEngine;

[System.Serializable]
public class WeaponFeedback
{
    [Header("Screen shake (degrees of camera rotation)")]
    [Tooltip("Firearms only: when a shot is fired.")]
    public float fireShake = 0.8f;
    public float hitShake = 0.5f;
    public float shakeTime = 0.18f;          // seconds

    [Header("Hitstop (seconds the game freezes)")]
    public float hitStop = 0.05f;
    public float killStop = 0.1f;
}
