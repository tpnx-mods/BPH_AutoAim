// Signatures only. The game loads its own assembly of this name.
namespace UnityEngine.InputSystem
{
    using UnityEngine.InputSystem.Controls;

    public class InputControl { }
    public class InputControl<T> : InputControl where T : new() { public T ReadValue() => throw null; }

    public class Keyboard
    {
        public static Keyboard current => throw null;
        public KeyControl f8Key => throw null;
    }

    public class Pointer
    {
        public DeltaControl delta => throw null;
    }

    public class Mouse : Pointer
    {
        public static Mouse current => throw null;
        public ButtonControl leftButton => throw null;
        public ButtonControl rightButton => throw null;
    }

    public class Gamepad
    {
        public static Gamepad current => throw null;
        public StickControl leftStick => throw null;
        public StickControl rightStick => throw null;
        public DpadControl dpad => throw null;
        public ButtonControl buttonSouth => throw null;
        public ButtonControl buttonEast => throw null;
        public ButtonControl buttonWest => throw null;
        public ButtonControl buttonNorth => throw null;
        public ButtonControl leftShoulder => throw null;
        public ButtonControl rightShoulder => throw null;
        public ButtonControl leftTrigger => throw null;
        public ButtonControl rightTrigger => throw null;
    }
}

namespace UnityEngine.InputSystem.Controls
{
    public class Vector2Control : InputControl<UnityEngine.Vector2> { }
    public class DeltaControl : Vector2Control { }
    public class StickControl : Vector2Control { }
    public class DpadControl : Vector2Control { }
    public class ButtonControl : InputControl<float>
    {
        public bool isPressed => throw null;
        public bool wasPressedThisFrame => throw null;
    }
    public class KeyControl : ButtonControl { }
}
