using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Pulls finished food from everywhere in view, then sends each piece where it is needed.</summary>
    public sealed class GravityGlove : Tool
    {
        private const float Angle = 22;
        private const float Range = 60;
        private const float Speed = 30;
        private const float SecondsPerItem = 0.07f;

        private float cooldown;

        public GravityGlove(ToolContext context) : base(context) { }

        public override ToolKind Kind => ToolKind.GravityGlove;
        public override string Name => "Găng trọng lực";

        public override string GetPrompt()
        {
            if (!Context.Hand.IsFull && FindSource() != null) return "Giữ chuột: hút món";
            return Context.Hand.IsEmpty ? null : $"Chuột phải: thả {Context.Hand.Items.Count} món về đúng chỗ";
        }

        public override void Hold(float deltaSeconds)
        {
            cooldown -= deltaSeconds;
            if (cooldown > 0 || Context.Hand.IsFull) return;
            Interactable source = FindSource();
            if (source == null) return;
            cooldown = SecondsPerItem;
            Context.Hand.Take(((IFoodSource)source).TakeFood());
            Context.Services.Juice.Burst(source.AimPoint, new Color(0.6f, 0.4f, 1), 5);
        }

        public override void PressSpecial()
        {
            var taken = new HashSet<Interactable>();
            foreach (CarriedItem item in Context.Hand.Items.ToArray())
            {
                Interactable target = FindPlaceFor(item, taken);
                if (target == null) continue;
                taken.Add(target);
                Context.Thrower.Throw(Context.Hand.Release(item), target, Speed);
            }
            if (taken.Count > 0) Context.Services.Juice.Shake(0.3f);
        }

        private Interactable FindSource() =>
            Context.Thrower.InView<Interactable>(Angle, Range).FirstOrDefault(station => station is IFoodSource source && source.HasFood);

        /// <summary>Finished dishes go to the customer who has waited longest, cooked meat goes to a board.</summary>
        private Interactable FindPlaceFor(CarriedItem item, ICollection<Interactable> taken)
        {
            IEnumerable<Interactable> free = Context.Services.Interactables
                .Where(target => target.isActiveAndEnabled && !taken.Contains(target) && target.CanReceive(item));
            if (!item.IsServable) return free.OfType<AssemblyBoard>().FirstOrDefault();
            return free.OfType<CustomerAvatar>()
                .Where(avatar => !avatar.Order.IsBlocked && avatar.Order.Judge(item.AsDish()) != FoodGrade.Rejected)
                .OrderBy(avatar => avatar.Order.PatienceLeft).FirstOrDefault();
        }
    }
}
