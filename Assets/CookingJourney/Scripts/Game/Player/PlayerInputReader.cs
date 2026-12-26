using UnityEngine;
using UnityEngine.InputSystem;

namespace CookingJourney.Game
{
    /// <summary>The only place that knows which input actions the game uses.</summary>
    public sealed class PlayerInputReader
    {
        private readonly InputAction move = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
        private readonly InputAction look = InputSystem.actions.FindAction("Player/Look", throwIfNotFound: true);
        private readonly InputAction use = InputSystem.actions.FindAction("Player/Attack", throwIfNotFound: true);

        public Vector2 Move => move.ReadValue<Vector2>();
        public Vector2 Look => look.ReadValue<Vector2>();
        public bool UsePressed => use.WasPressedThisFrame();
        public static bool CancelPressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
    }
}
