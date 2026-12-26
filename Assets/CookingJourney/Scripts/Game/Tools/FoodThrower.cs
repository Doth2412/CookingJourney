using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Finds what the player means to hit and sends food there.</summary>
    public sealed class FoodThrower
    {
        private readonly GameServices services;
        private readonly Transform eye;

        public FoodThrower(GameServices services, Transform eye)
        {
            this.services = services;
            this.eye = eye;
        }

        /// <summary>Everything within an angle of the view, closest to the centre first.</summary>
        public IEnumerable<T> InView<T>(float maxAngle, float range) where T : Interactable => services.Interactables.OfType<T>()
            .Where(target => target.isActiveAndEnabled && Vector3.Distance(eye.position, target.AimPoint) <= range)
            .Select(target => (target, angle: Vector3.Angle(eye.forward, target.AimPoint - eye.position)))
            .Where(candidate => candidate.angle <= maxAngle)
            .OrderBy(candidate => candidate.angle)
            .Select(candidate => candidate.target);

        public Interactable FindTargetFor(CarriedItem item, float maxAngle, float range) =>
            InView<Interactable>(maxAngle, range).FirstOrDefault(target => target.CanReceive(item));

        public void Throw(CarriedItem item, Interactable target, float speed)
        {
            item.gameObject.AddComponent<FlyingFood>().Launch(services, item, target, eye.forward, speed);
            services.Audio.Play(Sound.Throw, eye.position);
        }
    }
}
