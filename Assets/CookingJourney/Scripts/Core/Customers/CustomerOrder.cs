using System;

namespace CookingJourney.Core
{
    /// <summary>One customer waiting at the counter for one dish.</summary>
    public sealed class CustomerOrder
    {
        private readonly float patienceSeconds;
        private float secondsLeft;

        public CustomerProfile Customer { get; }
        public Recipe Recipe { get; }
        public double Price { get; }
        public int Spot { get; }
        public float PatienceLeft => Math.Max(0f, secondsLeft / patienceSeconds);
        public bool HasRunOut => secondsLeft <= 0;
        public int FansLeft { get; private set; }
        public bool IsBlocked => FansLeft > 0;

        /// <summary>True while a machine is making or bringing this order.</summary>
        public bool IsClaimedByMachine { get; internal set; }

        /// <summary>True once the player has a dish for this order. It is only a hint, the order stays open.</summary>
        public bool IsPlannedByPlayer { get; set; }

        public CustomerOrder(CustomerProfile customer, Recipe recipe, double price, int spot, float patienceFactor)
        {
            Customer = customer;
            Recipe = recipe;
            Price = price;
            Spot = spot;
            FansLeft = customer.Fans;
            patienceSeconds = customer.PatienceSeconds * patienceFactor;
            secondsLeft = patienceSeconds;
        }

        public void Wait(float deltaSeconds) => secondsLeft -= deltaSeconds;

        public void ChaseOffFan() => FansLeft = Math.Max(0, FansLeft - 1);

        public FoodGrade Judge(Dish dish)
        {
            if (!Customer.AcceptsAnything && !Recipe.Matches(dish)) return FoodGrade.Rejected;
            return Customer.OnlyPerfect && dish.Grade != FoodGrade.Perfect ? FoodGrade.Rejected : dish.Grade;
        }
    }
}
