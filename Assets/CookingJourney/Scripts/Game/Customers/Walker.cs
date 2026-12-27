using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Moves someone in a straight line and turns them that way.</summary>
    public sealed class Walker
    {
        private const float MinSpeed = 2.6f;
        private const float MaxSeconds = 4f;

        private readonly Transform walker;
        private Vector3 destination;
        private float speed;

        public Walker(Transform walker) => this.walker = walker;

        public void GoTo(Vector3 point)
        {
            destination = point;
            speed = Mathf.Max(MinSpeed, Vector3.Distance(walker.position, point) / MaxSeconds);
        }

        /// <summary>Returns false once the destination is reached.</summary>
        public bool Step()
        {
            Vector3 path = destination - walker.position;
            if (path.magnitude <= 0.05f) return false;
            walker.position = Vector3.MoveTowards(walker.position, destination, speed * Time.deltaTime);
            path.y = 0;
            if (path.sqrMagnitude > 0.01f) walker.rotation = Quaternion.LookRotation(path);
            return true;
        }
    }
}
