// PlayerInputReader.cs
// Folder: Assets/Afterfall/Scripts/Player/
//
// The ONLY script that knows which keys and buttons are used.
// Other scripts ask "where does the player want to move?" instead of
// "is W pressed?". This makes rebinding, gamepads and future co-op easier.

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    // An InputAction is a named action that can have several bindings.
    // We create them in code, so there is no asset to set up in the Editor.
    private InputAction moveAction;
    private InputAction mouseLookAction;
    private InputAction stickLookAction;
    private InputAction sprintAction;
    private InputAction crouchAction;
    private InputAction attackAction;
    private InputAction interactAction;
    private InputAction inventoryAction;
    private InputAction aimAction;
    private InputAction reloadAction;
    private InputAction restartAction;

    // "=>" makes a read-only property: the value is read each time it is asked for.
    public Vector2 Move => moveAction.ReadValue<Vector2>();

    // Mouse delta = how far the mouse moved during this frame (in pixels).
    public Vector2 MouseLook => mouseLookAction.ReadValue<Vector2>();

    // Stick = how far the stick is tilted right now (-1 to 1).
    public Vector2 StickLook => stickLookAction.ReadValue<Vector2>();

    public bool IsSprintHeld => sprintAction.IsPressed();

    // True only during the one frame in which the button went down.
    public bool CrouchPressed => crouchAction.WasPressedThisFrame();
    public bool AttackPressed => attackAction.WasPressedThisFrame();
    public bool InteractPressed => interactAction.WasPressedThisFrame();
    public bool InventoryPressed => inventoryAction.WasPressedThisFrame();

    public bool IsAimHeld => aimAction.IsPressed();           // hold to aim
    public bool ReloadPressed => reloadAction.WasPressedThisFrame();

    public bool RestartPressed => restartAction.WasPressedThisFrame();  // after death

    // Which number key (1-9) went down this frame? Returns 0-8, or -1 for none.
    public int PressedSlot()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return -1;

        for (int i = 0; i < 9; i++)
        {
            // Digit1, Digit2 ... Digit9 follow each other in the Key list.
            if (keyboard[Key.Digit1 + i].wasPressedThisFrame) return i;
        }

        return -1;
    }

    private void Awake()
    {
        // Movement: WASD combined into one Vector2, or the left stick.
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddBinding("<Gamepad>/leftStick");

        // Mouse and stick are separate because they need different math.
        mouseLookAction = new InputAction("MouseLook", InputActionType.Value, "<Mouse>/delta");
        stickLookAction = new InputAction("StickLook", InputActionType.Value, "<Gamepad>/rightStick");

        sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
        sprintAction.AddBinding("<Gamepad>/leftStickPress");

        crouchAction = new InputAction("Crouch", InputActionType.Button, "<Keyboard>/c");
        crouchAction.AddBinding("<Gamepad>/buttonEast");

        attackAction = new InputAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
        attackAction.AddBinding("<Gamepad>/rightTrigger");

        interactAction = new InputAction("Interact", InputActionType.Button, "<Keyboard>/e");
        interactAction.AddBinding("<Gamepad>/buttonWest");

        inventoryAction = new InputAction("Inventory", InputActionType.Button, "<Keyboard>/tab");

        restartAction = new InputAction("Restart", InputActionType.Button, "<Keyboard>/enter");
        restartAction.AddBinding("<Gamepad>/start");

        aimAction = new InputAction("Aim", InputActionType.Button, "<Mouse>/rightButton");
        aimAction.AddBinding("<Gamepad>/leftTrigger");

        reloadAction = new InputAction("Reload", InputActionType.Button, "<Keyboard>/r");
        reloadAction.AddBinding("<Gamepad>/buttonNorth");
    }

    // Actions only report input while they are enabled.
    private void OnEnable()
    {
        moveAction.Enable();
        mouseLookAction.Enable();
        stickLookAction.Enable();
        sprintAction.Enable();
        crouchAction.Enable();
        attackAction.Enable();
        interactAction.Enable();
        inventoryAction.Enable();
        aimAction.Enable();
        reloadAction.Enable();
        restartAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        mouseLookAction.Disable();
        stickLookAction.Disable();
        sprintAction.Disable();
        crouchAction.Disable();
        attackAction.Disable();
        interactAction.Disable();
        inventoryAction.Disable();
        aimAction.Disable();
        reloadAction.Disable();
        restartAction.Disable();
    }

    // Free the memory used by the actions when the player is destroyed.
    private void OnDestroy()
    {
        moveAction.Dispose();
        mouseLookAction.Dispose();
        stickLookAction.Dispose();
        sprintAction.Dispose();
        crouchAction.Dispose();
        attackAction.Dispose();
        interactAction.Dispose();
        inventoryAction.Dispose();
        aimAction.Dispose();
        reloadAction.Dispose();
        restartAction.Dispose();
    }
}
