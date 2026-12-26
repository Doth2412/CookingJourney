using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A dish from a machine, flying to its customer on a small drone.</summary>
    public sealed class DeliveryView : Interactable, ISeasonable
    {
        private const float CruiseHeight = 1.7f;

        private Delivery delivery;
        private Transform customer;
        private Vector3 start;
        private Renderer drone;

        public bool CanSeason => delivery.Dish.CanSeason;

        public void Initialize(Delivery newDelivery, Transform model, Vector3 origin, Transform goal, Material material)
        {
            delivery = newDelivery;
            start = origin;
            customer = goal;
            transform.position = origin;
            model.SetParent(transform, false);
            drone = CreateDrone(material);
            var area = gameObject.AddComponent<SphereCollider>();
            area.isTrigger = true;
            area.radius = 0.35f;
        }

        public override string GetPrompt(PlayerHand hand) => null;
        public override void Interact(PlayerHand hand) { }

        public void Season()
        {
            delivery.Season();
            drone.material.color = new Color(1, 0.8f, 0.2f);
            Services.Juice.Burst(transform.position, new Color(1, 0.8f, 0.2f), 10);
            Services.Audio.Play(Sound.Season, transform.position);
        }

        private void Update()
        {
            if (customer == null) return;
            Vector3 end = customer.position + Vector3.up;
            Vector3 position = Vector3.Lerp(start, end, delivery.Progress);
            float cruise = Mathf.Sin(delivery.Progress * Mathf.PI) * Mathf.Max(0.4f, CruiseHeight - Mathf.Min(start.y, end.y));
            transform.position = position + Vector3.up * (cruise + Mathf.Sin(Time.time * 6) * 0.04f);
        }

        private Renderer CreateDrone(Material material)
        {
            GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(plate.GetComponent<Collider>());
            plate.transform.SetParent(transform, false);
            plate.transform.localPosition = Vector3.down * 0.03f;
            plate.transform.localScale = new Vector3(0.36f, 0.02f, 0.36f);
            var plateRenderer = plate.GetComponent<Renderer>();
            plateRenderer.sharedMaterial = material;
            plateRenderer.material.color = new Color(0.75f, 0.8f, 0.85f);
            return plateRenderer;
        }
    }
}
