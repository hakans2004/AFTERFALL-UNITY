// PlayerStamina.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// Keeps track of stamina. It does not know WHY stamina is used:
// sprinting uses it now, melee attacks can use it later (M3).

using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [Header("Amounts")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float currentStamina;          // visible so you can watch it in Play mode

    [Header("Recovery")]
    [SerializeField] private float recoveryPerSecond = 15f;
    [SerializeField] private float recoveryDelay = 1f;      // pause after use, in seconds

    [Tooltip("After running out, this much is needed before sprinting again.")]
    [SerializeField] private float exhaustedThreshold = 25f;

    // Read-only values for other scripts (and the UI later).
    public bool IsExhausted { get; private set; }
    public float Normalized => currentStamina / maxStamina; // 0 = empty, 1 = full

    // Other systems (thirst, injuries) can slow recovery. 1 = normal.
    public float RecoveryMultiplier { get; set; } = 1f;

    private float timeSinceUse;

    private void Awake()
    {
        currentStamina = maxStamina;
    }

    // Call this whenever something costs stamina.
    public void Use(float amount)
    {
        currentStamina = Mathf.Max(0f, currentStamina - amount);
        timeSinceUse = 0f;

        if (currentStamina <= 0f)
        {
            IsExhausted = true;
        }
    }

    private void Update()
    {
        timeSinceUse += Time.deltaTime;

        if (timeSinceUse < recoveryDelay)
        {
            return;
        }

        currentStamina = Mathf.Min(maxStamina, currentStamina
            + recoveryPerSecond * RecoveryMultiplier * Time.deltaTime);

        // The threshold stops the player from stutter-sprinting at zero.
        if (currentStamina >= exhaustedThreshold)
        {
            IsExhausted = false;
        }
    }
}
