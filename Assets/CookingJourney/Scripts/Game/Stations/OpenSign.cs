using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Turns the closed restaurant into an open kitchen. The side the cook sees says what the restaurant is now.</summary>
    public sealed class OpenSign : Interactable
    {
        private const float TurnSpeed = 10f;

        [Tooltip("Its back says closed and its front says open.")]
        [SerializeField] private Transform sign;

        public override string GetPrompt(PlayerHand hand) =>
            Session.Day.Phase == DayPhase.Management ? "Lật bảng: MỞ CỬA" : null;

        public override void Interact(PlayerHand hand)
        {
            Session.Day.OpenKitchen();
            Services.Audio.Play(Sound.Flip, transform.position);
        }

        private void Update()
        {
            if (Services == null) return;
            float angle = Session.Day.Phase == DayPhase.Management ? 0 : 180;
            sign.localRotation = Quaternion.Slerp(sign.localRotation, Quaternion.Euler(0, angle, 0), TurnSpeed * Time.deltaTime);
        }
    }
}
