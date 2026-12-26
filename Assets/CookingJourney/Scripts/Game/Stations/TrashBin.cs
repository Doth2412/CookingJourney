namespace CookingJourney.Game
{
    public sealed class TrashBin : Interactable
    {
        public override string GetPrompt(PlayerHand hand) => hand.IsEmpty ? null : $"Bỏ {hand.Held.DisplayName}";

        public override void Interact(PlayerHand hand) => Receive(hand.Release());

        public override bool CanReceive(CarriedItem item) => true;

        public override void Receive(CarriedItem item)
        {
            Destroy(item.gameObject);
            Services.Audio.Play(Sound.Trash, transform.position);
        }
    }
}
