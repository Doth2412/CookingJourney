using UnityEngine;
using UnityEngine.InputSystem;

namespace CookingJourney.Game
{
    /// <summary>The only place that knows which keys and actions the game uses.</summary>
    public sealed class PlayerInputReader
    {
        private static readonly Key[] ToolKeys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4 };

        private readonly InputAction move = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
        private readonly InputAction look = InputSystem.actions.FindAction("Player/Look", throwIfNotFound: true);
        private readonly InputAction use = InputSystem.actions.FindAction("Player/Attack", throwIfNotFound: true);

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => look.ReadValue<Vector2>();
        public bool UsePressed => use.WasPressedThisFrame();
        public bool UseHeld => use.IsPressed();
        public bool SpecialPressed => Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        public bool SeasonHeld => Keyboard.current != null && Keyboard.current.eKey.isPressed;
        public bool DropPressed => Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame;
        public static bool CancelPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        /// <summary>The number key pressed in this frame, counted from zero, or -1.</summary>
        public int ToolKeyPressed
        {
            get
            {
                for (int i = 0; i < ToolKeys.Length; i++)
                    if (Keyboard.current != null && Keyboard.current[ToolKeys[i]].wasPressedThisFrame) return i;
                return -1;
            }
        }

        /// <summary>One step per notch of the mouse wheel.</summary>
        public int ToolScroll
        {
            get
            {
                float scroll = Mouse.current != null ? Mouse.current.scroll.ReadValue().y : 0;
                return Mathf.Approximately(scroll, 0) ? 0 : scroll > 0 ? -1 : 1;
            }
        }
    }
}
