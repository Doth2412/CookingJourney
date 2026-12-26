using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Turns the closed restaurant into an open kitchen.</summary>
    public sealed class OpenSign : Interactable
    {
        [SerializeField] private Renderer sign;

        public override string GetPrompt(PlayerHand hand) =>
            Session.Day.Phase == DayPhase.Management ? "Lật bảng: MỞ CỬA" : null;

        public override void Interact(PlayerHand hand)
        {
            Session.Day.OpenKitchen();
            Services.Audio.Play(Sound.Flip, transform.position);
        }

        protected override void OnConstructed()
        {
            Session.Day.PhaseChanged += Show;
            Show(Session.Day.Phase);
        }

        private void Show(DayPhase phase) =>
            sign.material.color = phase == DayPhase.Management ? new Color(0.85f, 0.2f, 0.2f) : new Color(0.2f, 0.75f, 0.3f);
    }
}
