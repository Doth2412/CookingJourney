using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The body of one customer. Mood shows through movement and colour, with no rig.</summary>
    public sealed class CustomerAvatar : Interactable
    {
        private const float WalkSpeed = 2.6f;
        private const float RefuseSeconds = 0.5f;

        [SerializeField] private Transform body;
        [SerializeField] private Renderer skin;
        [SerializeField] private Transform bubbleAnchor;

        private Color calmColor;
        private Vector3 destination;
        private float refuseTimeLeft;
        private bool isLeaving;

        public CustomerOrder Order { get; private set; }
        public Vector3 BubblePosition => bubbleAnchor.position;
        public bool IsWaiting => !isLeaving;

        public void Enter(CustomerOrder order, Color color, Vector3 spot)
        {
            Order = order;
            calmColor = color;
            skin.material.color = color;
            destination = spot;
        }

        public void Leave(Vector3 door)
        {
            isLeaving = true;
            destination = door;
        }

        public void ShowRefusal() => refuseTimeLeft = RefuseSeconds;

        public override string GetPrompt(PlayerHand hand) =>
            IsWaiting && !hand.IsEmpty && hand.Held.IsServable ? $"Đưa {hand.Held.DisplayName} cho {Order.Customer.Name}" : null;

        public override void Interact(PlayerHand hand)
        {
            if (Session.Day.Shift.TryServe(Order, hand.Held.AsDish())) hand.Discard();
        }

        private void Update()
        {
            Vector3 path = destination - transform.position;
            bool isWalking = path.magnitude > 0.05f;
            if (isWalking)
            {
                transform.position = Vector3.MoveTowards(transform.position, destination, WalkSpeed * Time.deltaTime);
                transform.rotation = Quaternion.LookRotation(path);
            }
            else if (isLeaving) Destroy(gameObject);
            else transform.rotation = Quaternion.LookRotation(Vector3.back);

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
