using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Food on the floor. It stays as it is until someone picks it up or the day ends.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class DroppedFood : Interactable
    {
        private CarriedItem item;

        public void Hold(CarriedItem dropped)
        {
            item = dropped;
            item.MoveTo(transform, Vector3.zero);
            var area = GetComponent<BoxCollider>();
            area.center = Vector3.up * 0.12f;
            area.size = new Vector3(0.35f, 0.25f, 0.35f);
            // Nobody should trip over a bun.
            area.isTrigger = true;
        }

        public override string GetPrompt(PlayerHand hand) => hand.IsFull ? null : $"Nhặt {item.DisplayName}";

        public override void Interact(PlayerHand hand)
        {
            hand.Take(item);
            Services.Audio.Play(Sound.Pick, transform.position);
            Destroy(gameObject);
        }

        public override void ResetForNewDay() => Destroy(gameObject);
    }
}
