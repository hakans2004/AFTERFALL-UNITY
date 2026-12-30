// PlayerDeath.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Turns off control when the player's health reaches zero.
// A death animation and game over screen can be added later.

using UnityEngine;

[RequireComponent(typeof(Health))]
public class PlayerDeath : MonoBehaviour
{
    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
        health.Died += HandleDeath;       // "+=" means: start listening
    }

    private void OnDestroy()
    {
        health.Died -= HandleDeath;       // always stop listening again
    }

    private void HandleDeath()
    {
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<PlayerCrouch>().enabled = false;
        GetComponent<PlayerMelee>().enabled = false;

        if (TryGetComponent(out PlayerFirearm firearm))
        {
            firearm.enabled = false;
        }

        if (TryGetComponent(out PlayerInteractor interactor))
        {
            interactor.enabled = false;
        }

        // velocity keeps the value of the last Move call, so move by zero once.
        // Without this the walk animation would keep playing.
        var controller = GetComponent<CharacterController>();
        controller.Move(Vector3.zero);

        // Off, so it does not push against the falling ragdoll.
        controller.enabled = false;
        Debug.Log("Player died.");
    }
}
