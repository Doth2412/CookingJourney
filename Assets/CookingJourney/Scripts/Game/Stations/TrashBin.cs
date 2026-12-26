namespace CookingJourney.Game
{
    public sealed class TrashBin : Interactable
    {
        public override string GetPrompt(PlayerHand hand) => hand.IsEmpty ? null : $"Bỏ {hand.Held.DisplayName}";

        public override void Interact(PlayerHand hand)
        {
            hand.Discard();
            Services.Audio.Play(Sound.Trash, transform.position);
        }
    }
}
