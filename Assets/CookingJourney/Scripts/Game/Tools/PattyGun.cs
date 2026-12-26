using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Shoots raw patties onto far griddles. The other button shoots a spatula that flips them.</summary>
    public sealed class PattyGun : Tool
    {
        private const string Ammo = "patty";
        private const float Angle = 16;
        private const float Range = 45;
        private const float Speed = 38;
        private const float SecondsPerShot = 0.16f;

        private readonly RestaurantAim<CookingSlot> flipAim;
        private float cooldown;

        public PattyGun(ToolContext context) : base(context) =>
            flipAim = new RestaurantAim<CookingSlot>(context.Thrower, Angle, Range);

        public override ToolKind Kind => ToolKind.PattyGun;
        public override string Name => "Súng patty";

        public override string GetPrompt()
        {
            if (Context.Session.Day.Phase == DayPhase.Management) return null;
            if (FindFlippable() != null) return "Chuột phải: bắn xẻng lật thịt";
            return FindEmptySlot() != null ? $"Giữ chuột: bắn thịt (còn {Context.Session.Pantry.Count(Ammo)})" : null;
        }

        public override void Hold(float deltaSeconds)
        {
            cooldown -= deltaSeconds;
            if (cooldown > 0 || Context.Session.Day.Phase == DayPhase.Management) return;
            Interactable target = (Interactable)FindEmptySlot() ?? FindBlockedCustomer();
            if (target == null) return;

            cooldown = SecondsPerShot;
            Ingredient ingredient = Context.Session.Pantry.Take(Ammo, Context.Session.Day.Forecast.IngredientCostFactor);
            IngredientItem patty = Context.Services.Food.CreateIngredient(ingredient, Context.Eye.TransformPoint(0.2f, -0.2f, 0.8f));
            if (target is CookingSlot slot) slot.Reserve(patty);
            Context.Thrower.Throw(patty, target, Speed);
            Context.Services.Audio.Play(Sound.Shot, Context.Eye.position);
            Context.Services.Juice.Shake(0.15f);
        }

        public override void PressSpecial()
        {
            CookingSlot slot = FindFlippable();
            if (slot == null) return;
            slot.FlipFromAfar();
            Context.Services.Juice.Burst(slot.AimPoint, Color.yellow, 10);
            Context.Services.Audio.Play(Sound.Shot, Context.Eye.position);
            Context.Services.Juice.Shake(0.25f);
        }

        private CookingSlot FindEmptySlot() => flipAim.Find(slot => slot.Accepts(Ammo) && slot.IsFree);
        private CookingSlot FindFlippable() => flipAim.Find(slot => slot.WantsFlip);
        private CustomerAvatar FindBlockedCustomer() =>
            Context.Thrower.InView<CustomerAvatar>(Angle, Range).FirstOrDefault(avatar => avatar.IsWaiting && avatar.Order.IsBlocked);
    }
}
