using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>One customer in the restaurant: walks in, waits, takes food and walks out.</summary>
    public sealed class CustomerAvatar : Interactable
    {
        private const float HoverHeight = 2.3f;

        [SerializeField] private Transform bubbleAnchor;
        [SerializeField] private GameObject fanModel;

        private CustomerBody body;
        private FanCrowd fans;
        private Walker walker;
        private Quaternion restRotation;
        private bool isLeaving;
        private bool isHappy;

        public CustomerOrder Order { get; private set; }
        public Vector3 BubblePosition => bubbleAnchor.position;
        public bool IsWaiting => !isLeaving;

        public void Enter(CustomerOrder order, CustomerLook look, Transform spot)
        {
            Order = order;
            body = new CustomerBody(Instantiate(look.model, transform, false).transform);
            fans = new FanCrowd(fanModel, transform, order.FansLeft);
            bubbleAnchor.localPosition = Vector3.up * look.bubbleHeight;
            restRotation = spot.rotation;
            walker = new Walker(transform);
            walker.GoTo(spot.position + (order.Customer.Floats ? Vector3.up * HoverHeight : Vector3.zero));
        }

        public void Leave(Vector3 door, bool happy)
        {
            isLeaving = true;
            isHappy = happy;
            walker.GoTo(door);
        }

        public void ShowRefusal() => body.Refuse();

        public override string GetPrompt(PlayerHand hand)
        {
            if (!IsWaiting || Order.Customer.Floats) return null;
            if (Order.IsBlocked) return $"Đuổi fan (còn {Order.FansLeft})";
            CarriedItem item = Choose(hand);
            return item != null ? $"Đưa {item.DisplayName} cho {Order.Customer.Name}" : null;
        }

        public override void Interact(PlayerHand hand)
        {
            if (Order.IsBlocked)
            {
                ChaseOffFan();
                return;
            }
            CarriedItem item = Choose(hand);
            if (Session.Day.Shift.TryServe(Order, item.AsDish())) Destroy(hand.Release(item).gameObject);
        }

        /// <summary>Any flying food scares fans away. Otherwise only a dish is welcome.</summary>
        public override bool CanReceive(CarriedItem item) => IsWaiting && (Order.IsBlocked || item.IsServable);

        public override void Receive(CarriedItem item)
        {
            if (Order.IsBlocked) ChaseOffFan();
            else if (!Session.Day.Shift.TryServe(Order, item.AsDish())) Services.Juice.Burst(AimPoint, item.Color, 14);
            Destroy(item.gameObject);
        }

        private static CarriedItem LastServable(PlayerHand hand)
        {
            for (int i = hand.Items.Count - 1; i >= 0; i--)
                if (hand.Items[i].IsServable) return hand.Items[i];
            return null;
        }

        private CarriedItem Choose(PlayerHand hand) => hand.FindFor(Order) ?? LastServable(hand);

        private void ChaseOffFan()
        {
            Order.ChaseOffFan();
            Vector3 position = fans.RemoveLast();
            Services.Juice.Burst(position + Vector3.up * 0.5f, Color.white, 10);
            Services.Audio.Play(Sound.Chase, position);
        }

        private void Update()
        {
            fans.Jump();
            if (walker.Step()) body.Walk(isHappy);
            else if (isLeaving) Destroy(gameObject);
            else
            {
                transform.rotation = restRotation;
                body.Wait(1 - Order.PatienceLeft);
            }
        }
    }
}
