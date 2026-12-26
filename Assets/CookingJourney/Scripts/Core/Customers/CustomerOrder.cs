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

        public CustomerOrder(CustomerProfile customer, Recipe recipe, double price, int spot, float patienceFactor)
        {
            Customer = customer;
            Recipe = recipe;
            Price = price;
            Spot = spot;
            patienceSeconds = customer.PatienceSeconds * patienceFactor;
            secondsLeft = patienceSeconds;
        }

        public void Wait(float deltaSeconds) => secondsLeft -= deltaSeconds;

        public FoodGrade Judge(Dish dish) => Recipe.Matches(dish) ? dish.Grade : FoodGrade.Rejected;
    }
}
