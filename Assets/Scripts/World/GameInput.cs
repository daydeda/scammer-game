using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player input shared by keyboard + mouse, gamepad and the on-screen touch controls.
/// The touch joystick (OnScreenStick) drives a virtual gamepad's left stick, so it reads through the same Move action.
/// Camera look comes from dragging the screen (LookArea) or the right stick.
/// </summary>
public static class GameInput
{
    static InputAction move, sprint, interact, advance, look, zoom;
    static Vector2 pendingLook;

    /// <summary>True while a dialogue, phone or chapter screen owns the input; the player can't walk or interact.</summary>
    public static bool Locked { get; set; }

    /// <summary>Shows the touch joystick on devices without a touchscreen too (for testing in the editor).</summary>
    public static bool ForceTouchControls { get; set; }

    public static bool UseTouchControls => ForceTouchControls || Application.isMobilePlatform || Touchscreen.current != null;

    public static Vector2 Move => Ensure() && !Locked ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero;
    public static bool Sprinting => Ensure() && !Locked && sprint.IsPressed();
    public static bool InteractPressed => Ensure() && !Locked && interact.WasPressedThisFrame();

    /// <summary>E, Space, Enter or the gamepad's south button: moves a dialogue on. Works while Locked.</summary>
    public static bool AdvancePressed => Ensure() && advance.WasPressedThisFrame();

    public static float Zoom => Ensure() && !Locked ? zoom.ReadValue<float>() : 0f;

    /// <summary>Adds a screen drag, in 1080p-normalised pixels.</summary>
    public static void AddLook(Vector2 delta) => pendingLook += delta;

    /// <summary>Look input since the last call, in 1080p-normalised pixels.</summary>
    public static Vector2 ConsumeLook()
    {
        Ensure();
        var stick = look.ReadValue<Vector2>() * (600f * Time.unscaledDeltaTime);
        var result = Locked ? Vector2.zero : pendingLook + stick;
        pendingLook = Vector2.zero;
        return result;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        move = null;
        pendingLook = Vector2.zero;
        Locked = false;
    }

    static bool Ensure()
    {
        if (move == null) Create();
        return true;
    }

    static void Create()
    {
        move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow").With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        move.AddBinding("<Gamepad>/leftStick");

        sprint = new InputAction("Sprint", InputActionType.Button);
        sprint.AddBinding("<Keyboard>/leftShift");
        sprint.AddBinding("<Keyboard>/rightShift");
        sprint.AddBinding("<Gamepad>/leftStickPress");

        interact = new InputAction("Interact", InputActionType.Button);
        interact.AddBinding("<Keyboard>/e");
        interact.AddBinding("<Gamepad>/buttonSouth");

        advance = new InputAction("Advance", InputActionType.Button);
        advance.AddBinding("<Keyboard>/e");
        advance.AddBinding("<Keyboard>/space");
        advance.AddBinding("<Keyboard>/enter");
        advance.AddBinding("<Gamepad>/buttonSouth");

        look = new InputAction("Look", InputActionType.Value, expectedControlType: "Vector2");
        look.AddBinding("<Gamepad>/rightStick");

        zoom = new InputAction("Zoom", InputActionType.Value, expectedControlType: "Axis");
        zoom.AddBinding("<Mouse>/scroll/y");

        foreach (var action in new[] { move, sprint, interact, advance, look, zoom }) action.Enable();
    }
}
