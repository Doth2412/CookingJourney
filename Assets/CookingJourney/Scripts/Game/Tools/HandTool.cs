using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>The bare hand: use what is close, throw to what is far.</summary>
    public sealed class HandTool : Tool
    {
        private const float ThrowAngle = 14;
        private const float ThrowRange = 30;
        private const float ThrowSpeed = 16;

        public HandTool(ToolContext context) : base(context) { }

        public override ToolKind Kind => ToolKind.Hand;
        public override string Name => "Tay";

        private bool CanThrow => Context.Stats.CanThrow && !Context.Hand.IsEmpty;

        public override string GetPrompt()
        {
            if (Context.Target != null && Context.Target.GetPrompt(Context.Hand) is string prompt) return prompt;
            if (Context.Hand.Held is IngredientItem drink && drink.NeedsShaking) return "Lắc chuột thật mạnh!";
            if (!CanThrow) return null;
            Interactable far = Context.Thrower.FindTargetFor(Context.Hand.Held, ThrowAngle, ThrowRange);
            return far != null ? $"Chuột phải: ném {Context.Hand.Held.DisplayName}" : null;
        }

        public override void Press()
        {
            if (Context.Target != null && Context.Target.GetPrompt(Context.Hand) != null) Context.Target.Interact(Context.Hand);
        }

        public override void PressSpecial()
        {
            if (!CanThrow) return;
            CarriedItem item = Context.Hand.Held;
            Interactable target = Context.Thrower.FindTargetFor(item, ThrowAngle, ThrowRange);
            Context.Thrower.Throw(Context.Hand.Release(), target, ThrowSpeed);
        }
    }
}
