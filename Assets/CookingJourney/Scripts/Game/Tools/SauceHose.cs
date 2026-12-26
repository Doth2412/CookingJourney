using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Seasons every flying dish in front of the player.</summary>
    public sealed class SauceHose : Tool
    {
        private const float Angle = 15;
        private const float Range = 30;
        private const float SecondsPerDrop = 0.04f;

        private static readonly Color SauceColor = new Color(0.85f, 0.25f, 0.1f);
        private float dropCooldown;

        public SauceHose(ToolContext context) : base(context) { }

        public override ToolKind Kind => ToolKind.SauceHose;
        public override string Name => "Vòi sốt";

        public override string GetPrompt() =>
            Context.Thrower.InView<DeliveryView>(Angle, Range).Any(dish => dish.CanSeason) ? "Giữ chuột: phun sốt" : null;

        public override void Hold(float deltaSeconds)
        {
            foreach (DeliveryView dish in Context.Thrower.InView<DeliveryView>(Angle, Range).Where(dish => dish.CanSeason).ToArray())
                dish.Season();

            dropCooldown -= deltaSeconds;
            if (dropCooldown > 0) return;
            dropCooldown = SecondsPerDrop;
            Vector3 muzzle = Context.Eye.TransformPoint(0.25f, -0.2f, 0.7f);
            Context.Services.Juice.Spray(muzzle, Context.Eye.forward, SauceColor);
            Context.Services.Audio.Play(Sound.Spray, muzzle);
        }
    }
}
