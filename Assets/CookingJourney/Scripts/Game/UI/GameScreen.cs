using System;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>A window that covers the game and can be opened and closed.</summary>
    public abstract class GameScreen
    {
        private const string HiddenClass = "hidden";

        /// <summary>Added a moment later, so that the window can grow into place.</summary>
        private const string OpenClass = "open";

        protected VisualElement Root { get; }
        public bool IsOpen => !Root.ClassListContains(HiddenClass);
        public event Action Toggled;

        /// <summary>True when Escape may close the window.</summary>
        public virtual bool CanCancel => true;

        protected GameScreen(VisualElement root) => Root = root;

        public void Open()
        {
            OnOpening();
            SetOpen(true);
        }

        public void Close()
        {
            if (IsOpen) SetOpen(false);
        }

        protected virtual void OnOpening() { }

        private void SetOpen(bool isOpen)
        {
            Root.EnableInClassList(HiddenClass, !isOpen);
            Root.RemoveFromClassList(OpenClass);
            if (isOpen) Root.schedule.Execute(() => Root.AddToClassList(OpenClass)).StartingIn(20);
            Toggled?.Invoke();
        }
    }
}
