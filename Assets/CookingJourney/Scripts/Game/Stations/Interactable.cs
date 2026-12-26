using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Something the player can click. Each station decides on its own what a click means.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        protected GameServices Services { get; private set; }
        protected GameSession Session => Services.Session;
        protected bool IsKitchenOpen => Session.Day.Phase != DayPhase.Management;

        public void Construct(GameServices services)
        {
            Services = services;
            OnConstructed();
        }

        /// <summary>Describes what a click would do, or null when it would do nothing.</summary>
        public abstract string GetPrompt(PlayerHand hand);

        /// <summary>Only called right after <see cref="GetPrompt"/> returned a prompt.</summary>
        public abstract void Interact(PlayerHand hand);

        /// <summary>Clears leftovers when the day ends.</summary>
        public virtual void ResetForNewDay() { }

        protected virtual void OnConstructed() { }
    }
}
