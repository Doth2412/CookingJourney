using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Something the player can click. Each station decides on its own what a click means.</summary>
    public abstract class Interactable : MonoBehaviour
    {
        private Collider aimCollider;

        protected GameServices Services { get; private set; }
        protected GameSession Session => Services.Session;
        protected bool IsKitchenOpen => Session.Day.Phase != DayPhase.Management;

        /// <summary>Where flying food should land.</summary>
        public Vector3 AimPoint
        {
            get
            {
                if (aimCollider == null) aimCollider = GetComponentInChildren<Collider>();
                return aimCollider != null ? aimCollider.bounds.center : transform.position;
            }
        }

        public void Construct(GameServices services)
        {
            Services = services;
            services.Interactables.Add(this);
            OnConstructed();
        }

        /// <summary>Describes what a click would do, or null when it would do nothing.</summary>
        public abstract string GetPrompt(PlayerHand hand);

        /// <summary>Only called right after <see cref="GetPrompt"/> returned a prompt.</summary>
        public abstract void Interact(PlayerHand hand);

        /// <summary>True when an item that flies here would be used.</summary>
        public virtual bool CanReceive(CarriedItem item) => false;

        /// <summary>Takes ownership of an item. Only called right after <see cref="CanReceive"/> returned true.</summary>
        public virtual void Receive(CarriedItem item) { }

        /// <summary>Clears leftovers when the day ends.</summary>
        public virtual void ResetForNewDay() { }

        protected virtual void OnConstructed() { }

        protected virtual void OnDestroy() => Services?.Interactables.Remove(this);
    }

    /// <summary>A station that finished food can be pulled out of.</summary>
    public interface IFoodSource
    {
        bool HasFood { get; }
        CarriedItem TakeFood();
    }

    /// <summary>Something the secret sauce works on.</summary>
    public interface ISeasonable
    {
        bool CanSeason { get; }
        void Season();
    }
}
