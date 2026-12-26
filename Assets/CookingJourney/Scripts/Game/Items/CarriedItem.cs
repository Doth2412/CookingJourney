using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Anything the player can hold.</summary>
    public abstract class CarriedItem : MonoBehaviour, ISeasonable
    {
        private const float SnapSpeed = 18f;
        private const float SquashSeconds = 0.25f;

        private Vector3 restPosition;
        private float squashLeft;
        private bool isFlying;

        public abstract string DisplayName { get; }

        /// <summary>True when it makes sense to hand this to a customer.</summary>
        public abstract bool IsServable { get; }

        /// <summary>The colour of the mess it makes.</summary>
        public abstract Color Color { get; }

        public abstract Dish AsDish();
        public bool CanSeason => IsServable && AsDish().CanSeason;
        public abstract void Season();

        /// <summary>Glides into its new place instead of jumping there.</summary>
        public void MoveTo(Transform parent, Vector3 localPosition)
        {
            isFlying = false;
            transform.SetParent(parent, true);
            restPosition = localPosition;
            squashLeft = SquashSeconds;
        }

        /// <summary>Lets someone else move the item, for example while it is thrown.</summary>
        public void LetGo()
        {
            isFlying = true;
            transform.SetParent(null, true);
            transform.localScale = Vector3.one;
        }

        protected virtual void Update()
        {
            if (isFlying) return;
            float blend = 1 - Mathf.Exp(-SnapSpeed * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, restPosition, blend);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.identity, blend);

            squashLeft = Mathf.Max(0, squashLeft - Time.deltaTime);
            float squash = Mathf.Sin(squashLeft / SquashSeconds * Mathf.PI) * 0.25f;
            transform.localScale = new Vector3(1 + squash, 1 - squash, 1 + squash);
        }
    }
}
