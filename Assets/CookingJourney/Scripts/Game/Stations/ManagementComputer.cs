using System;
using CookingJourney.Core;

namespace CookingJourney.Game
{
    public sealed class ManagementComputer : Interactable
    {
        public event Action Opened;

        public override string GetPrompt(PlayerHand hand) =>
            Session.Day.Phase == DayPhase.Management && !Session.Campaign.IsEpilogue ? "Quản lý quán" : null;

        public override void Interact(PlayerHand hand) => Opened?.Invoke();
    }
}
