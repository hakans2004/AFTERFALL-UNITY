// PlayerInteractor.cs
// Folder: Assets/Afterfall/Scripts/Interaction/
//
// Finds the interactable thing the player is most directly looking toward,
// and uses it when the interact button is pressed.

using UnityEngine;

[RequireComponent(typeof(PlayerInputReader))]
[RequireComponent(typeof(PlayerLook))]
public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float reach = 2f;                  // metres
    [SerializeField] private LayerMask interactableLayers;      // set to "Interactable"
    [SerializeField] private LayerMask wallLayers = ~0;         // things that block reaching

    // Read by the HUD to show the prompt. Null = nothing in reach.
    public IInteractable Current { get; private set; }

    private PlayerInputReader input;
    private PlayerLook look;

    private void Awake()
    {
        input = GetComponent<PlayerInputReader>();
        look = GetComponent<PlayerLook>();
    }

    private void Update()
    {
        Current = FindBest();

        if (Current != null && input.InteractPressed)
        {
            Current.Interact(gameObject);
            Current = null;               // it may have just been destroyed
        }
    }

    // Also clear the prompt when this script is switched off (death).
    private void OnDisable()
    {
        Current = null;
    }

    private IInteractable FindBest()
    {
        Vector3 chest = transform.position + Vector3.up;
        Vector3 forward = Quaternion.Euler(0f, look.Yaw, 0f) * Vector3.forward;

        // "Collide" includes trigger colliders, which pickups use.
        Collider[] nearby = Physics.OverlapSphere(
            chest, reach, interactableLayers, QueryTriggerInteraction.Collide);

        IInteractable best = null;
        float bestScore = 0.3f;           // ignore things far off to the side

        foreach (Collider other in nearby)
        {
            if (!other.TryGetComponent(out IInteractable candidate)) continue;

            Vector3 flat = other.bounds.center - transform.position;
            flat.y = 0f;

            // Dot product: 1 = straight ahead, 0 = to the side, -1 = behind.
            float score = Vector3.Dot(forward, flat.normalized);

            if (score <= bestScore || IsBlocked(chest, other)) continue;

            best = candidate;
            bestScore = score;
        }

        return best;
    }

    // No picking things up through walls.
    private bool IsBlocked(Vector3 from, Collider target)
    {
        int mask = wallLayers & ~(1 << gameObject.layer);

        if (!Physics.Linecast(from, target.bounds.center, out RaycastHit hit, mask,
                QueryTriggerInteraction.Ignore))
        {
            return false;
        }

        // A solid object such as a crate is hit by its own line. That is not a wall.
        return hit.collider != target;
    }
}
