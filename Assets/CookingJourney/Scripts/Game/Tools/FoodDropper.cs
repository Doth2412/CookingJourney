using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Puts food on the floor near the player, where it can be seen and picked up again.</summary>
    public sealed class FoodDropper
    {
        private const float Reach = 0.8f;
        private const float NearestGoodDistance = 0.5f;
        private const float FoodRadius = 0.18f;
        private const float KneeHeight = 0.35f;

        /// <summary>Straight ahead first, then further and further to the sides.</summary>
        private static readonly float[] Angles = { 0, 35, -35, 70, -70, 105, -105, 140, -140, 180 };

        private readonly GameServices services;
        private readonly Transform body;

        public FoodDropper(GameServices services, Transform body)
        {
            this.services = services;
            this.body = body;
        }

        public void Drop(CarriedItem item)
        {
            var place = new GameObject("Dropped food").AddComponent<DroppedFood>();
            place.transform.position = FindSpot();
            place.Hold(item);
            place.Construct(services);
            services.Audio.Play(Sound.Place, place.transform.position);
        }

        /// <summary>The first direction with enough room. When everything is crowded, the one with the most room.</summary>
        private Vector3 FindSpot()
        {
            Vector3[] spots = Angles.Select(FloorTowards).ToArray();
            foreach (Vector3 spot in spots)
                if (DistanceTo(spot) >= NearestGoodDistance && !IsTaken(spot)) return spot;
            return spots.OrderByDescending(DistanceTo).First();
        }

        private float DistanceTo(Vector3 spot) => Vector3.ProjectOnPlane(spot - body.position, Vector3.up).magnitude;

        private Vector3 FloorTowards(float angle)
        {
            Vector3 knee = body.position + Vector3.up * KneeHeight;
            Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.ProjectOnPlane(body.forward, Vector3.up).normalized;
            // All layers, because the walls that only stop the player should stop food as well.
            bool isBlocked = Physics.SphereCast(knee, FoodRadius, direction, out RaycastHit wall, Reach, Physics.AllLayers, QueryTriggerInteraction.Ignore);
            Vector3 above = knee + direction * (isBlocked ? wall.distance : Reach);
            return Physics.Raycast(above, Vector3.down, out RaycastHit floor, KneeHeight * 2, Physics.AllLayers, QueryTriggerInteraction.Ignore)
                ? floor.point
                : body.position;
        }

        private bool IsTaken(Vector3 spot)
        {
            IEnumerable<DroppedFood> others = services.Interactables.OfType<DroppedFood>();
            return others.Any(food => Vector3.Distance(food.transform.position, spot) < FoodRadius * 2);
        }
    }
}
