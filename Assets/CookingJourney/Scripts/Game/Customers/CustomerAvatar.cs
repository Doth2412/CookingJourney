using System.Collections.Generic;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The body of one customer. Mood shows through movement and colour, with no rig.</summary>
    public sealed class CustomerAvatar : Interactable
    {
        private const float MinWalkSpeed = 2.6f;
        private const float MaxWalkSeconds = 4f;
        private const float RefuseSeconds = 0.5f;
        private const float HoverHeight = 2.3f;

        [SerializeField] private Transform body;
        [SerializeField] private Renderer skin;
        [SerializeField] private Transform bubbleAnchor;

        private readonly List<GameObject> fans = new List<GameObject>();
        private Color calmColor;
        private Vector3 destination;
        private Quaternion restRotation;
        private float walkSpeed;
        private float refuseTimeLeft;
        private bool isLeaving;

        public CustomerOrder Order { get; private set; }
        public Vector3 BubblePosition => bubbleAnchor.position;
        public bool IsWaiting => !isLeaving;

        public void Enter(CustomerOrder order, CustomerLook look, Transform spot)
        {
            Order = order;
            calmColor = look.color;
            skin.material.color = look.color;
            transform.localScale = look.scale;
            restRotation = spot.rotation;
            GoTo(spot.position + (order.Customer.Floats ? Vector3.up * HoverHeight : Vector3.zero));
            AddHat(look);
            for (int i = 0; i < order.FansLeft; i++) AddFan(i, order.Customer.Fans);
        }

        public void Leave(Vector3 door)
        {
            isLeaving = true;
            GoTo(door);
        }

        public void ShowRefusal() => refuseTimeLeft = RefuseSeconds;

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
            GameObject fan = fans[fans.Count - 1];
            fans.RemoveAt(fans.Count - 1);
            Services.Juice.Burst(fan.transform.position + Vector3.up * 0.5f, Color.white, 10);
            Services.Audio.Play(Sound.Refuse, fan.transform.position);
            Destroy(fan);
        }

        private void GoTo(Vector3 point)
        {
            destination = point;
            walkSpeed = Mathf.Max(MinWalkSpeed, Vector3.Distance(transform.position, point) / MaxWalkSeconds);
        }

        private void AddHat(CustomerLook look)
        {
            if (look.hatSize == Vector3.zero) return;
            Transform hat = CreatePart(look.hatShape, body, look.hatColor);
            hat.localPosition = new Vector3(0, 1.7f + look.hatSize.y / 2, 0);
            hat.localScale = look.hatSize;
        }

        private void AddFan(int index, int count)
        {
            Transform fan = CreatePart(PrimitiveType.Capsule, transform, Color.HSVToRGB((float)index / count, 0.6f, 0.9f));
            float angle = Mathf.Lerp(-70, 70, count > 1 ? (float)index / (count - 1) : 0.5f);
            fan.localPosition = Quaternion.Euler(0, angle, 0) * Vector3.forward * 0.75f + Vector3.up * 0.4f;
            fan.localScale = new Vector3(0.35f, 0.4f, 0.35f);
            fans.Add(fan.gameObject);
        }

        private Transform CreatePart(PrimitiveType shape, Transform parent, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(shape);
            Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            var partRenderer = part.GetComponent<Renderer>();
            partRenderer.sharedMaterial = skin.sharedMaterial;
            partRenderer.material.color = color;
            return part.transform;
        }

        private void Update()
        {
            Vector3 path = destination - transform.position;
            bool isWalking = path.magnitude > 0.05f;
            if (isWalking)
            {
                transform.position = Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime);
                path.y = 0;
                if (path.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(path);
            }
            else if (isLeaving) Destroy(gameObject);
            else transform.rotation = restRotation;

            Animate(isWalking);
        }

        private void Animate(bool isWalking)
        {
            refuseTimeLeft = Mathf.Max(0, refuseTimeLeft - Time.deltaTime);
            float anger = isLeaving ? 0 : 1 - Order.PatienceLeft;
            float bounceSpeed = isWalking ? 14 : Mathf.Lerp(3, 16, anger);
            float bounceHeight = isWalking ? 0.08f : Mathf.Lerp(0.01f, 0.05f, anger);
            body.localPosition = Vector3.up * (Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed)) * bounceHeight);
            float shake = refuseTimeLeft > 0 ? Mathf.Sin(Time.time * 45) * 18 : 0;
            body.localRotation = Quaternion.Euler(0, shake, 0);
            skin.material.color = Color.Lerp(calmColor, new Color(0.9f, 0.15f, 0.1f), Mathf.InverseLerp(0.5f, 1, anger));
        }
    }
}
