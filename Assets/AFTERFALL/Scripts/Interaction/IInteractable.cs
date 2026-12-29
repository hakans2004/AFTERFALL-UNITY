// IInteractable.cs
// Folder: Assets/Afterfall/Scripts/Interaction/
//
// An INTERFACE is a promise: any class that uses it must have these members.
// The player only knows about this promise, so doors, containers or switches
// can be added later without changing the player scripts.

using UnityEngine;

public interface IInteractable
{
    // Text shown on screen, for example "Pick up Water".
    string Prompt { get; }

    // "user" is the object doing the interacting (the player).
    void Interact(GameObject user);
}
