using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>Ends the prep and lets customers in.</summary>
    public sealed class ServiceBell : Interactable
    {
        public override string GetPrompt(PlayerHand hand) =>
            Session.Day.Phase == DayPhase.Prep ? "Rung chuông đón khách" : null;

        public override void Interact(PlayerHand hand)
        {
            Services.Audio.Play(Sound.Bell, transform.position);
            Session.Day.StartService();
        }
    }
}
