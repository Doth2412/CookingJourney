using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Food in the air. It follows its target, and makes a mess when it misses.</summary>
    public sealed class FlyingFood : MonoBehaviour
    {
        private const float MissDistance = 9f;

        private GameServices services;
        private CarriedItem item;
        private Interactable target;
        private Vector3 start;
        private Vector3 missPoint;
        private float seconds;
        private float elapsed;
        private float arcHeight;

        public void Launch(GameServices gameServices, CarriedItem thrownItem, Interactable aimedAt, Vector3 direction, float speed)
        {
            services = gameServices;
            item = thrownItem;
            target = aimedAt;
            item.LetGo();
            start = transform.position;
            missPoint = Physics.Raycast(start, direction, out RaycastHit hit, MissDistance)
                ? hit.point
                : start + direction * MissDistance + Vector3.down * 2;
            float distance = Vector3.Distance(start, Destination);
            seconds = Mathf.Max(0.15f, distance / speed);
            arcHeight = Mathf.Min(1.6f, distance * 0.1f);
        }

        private Vector3 Destination => target != null ? target.AimPoint : missPoint;

        private void Update()
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / seconds);
            transform.position = Vector3.Lerp(start, Destination, progress) + Vector3.up * (Mathf.Sin(progress * Mathf.PI) * arcHeight);
            transform.Rotate(540 * Time.deltaTime, 200 * Time.deltaTime, 0);
            if (progress >= 1) Land();
        }

        private void Land()
        {
            Destroy(this);
            if (target != null && target.CanReceive(item))
            {
                target.Receive(item);
                return;
            }
            services.Juice.Burst(transform.position, item.Color, 14);
            services.Audio.Play(Sound.Splat, transform.position);
            Destroy(gameObject);
        }
    }
}
