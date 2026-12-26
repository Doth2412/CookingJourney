using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Anything the player can hold.</summary>
    public abstract class CarriedItem : MonoBehaviour
    {
        private const float SnapSpeed = 18f;

        private Vector3 restPosition;

        public abstract string DisplayName { get; }

        /// <summary>True when it makes sense to hand this to a customer.</summary>
        public abstract bool IsServable { get; }

        public abstract Dish AsDish();

        /// <summary>Glides into its new place instead of jumping there.</summary>
        public void MoveTo(Transform parent, Vector3 localPosition)
        {
            transform.SetParent(parent, true);
            restPosition = localPosition;
        }

        protected virtual void Update()
        {
            float blend = 1 - Mathf.Exp(-SnapSpeed * Time.deltaTime);
            transform.localPosition = Vector3.Lerp(transform.localPosition, restPosition, blend);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.identity, blend);
        }
    }
}
