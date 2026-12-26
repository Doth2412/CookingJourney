using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Finds what the player looks at and uses it on click.</summary>
    public sealed class PlayerInteractor : MonoBehaviour
    {
        private const float Reach = 2.8f;
        private const float AimRadius = 0.06f;

        [SerializeField] private Transform eye;
        [SerializeField] private PlayerHand hand;
        [SerializeField] private PlayerController controller;

        private PlayerInputReader input;

        /// <summary>What the player looks at, or null.</summary>
        public Interactable Target { get; private set; }

        /// <summary>What a click would do now, or null.</summary>
        public string Prompt { get; private set; }

        private void Awake() => input = new PlayerInputReader();

        private void Update()
        {
            Target = controller.HasControl ? FindTarget() : null;
            Prompt = Target != null ? Target.GetPrompt(hand) : null;
            if (Prompt != null && input.UsePressed) Target.Interact(hand);
        }

        /// <summary>A precise ray wins. A thicker one forgives a near miss.</summary>
        private Interactable FindTarget()
        {
            var ray = new Ray(eye.position, eye.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, Reach) && hit.collider.GetComponentInParent<Interactable>() is Interactable exact)
                return exact;
            return Physics.SphereCast(ray, AimRadius, out hit, Reach) ? hit.collider.GetComponentInParent<Interactable>() : null;
        }
    }
}
