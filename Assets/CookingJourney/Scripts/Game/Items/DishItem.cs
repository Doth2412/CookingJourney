using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A finished burger.</summary>
    public sealed class DishItem : CarriedItem
    {
        private Dish dish;

        public override string DisplayName => dish.Grade == FoodGrade.Perfect ? "Burger hoàn hảo" : "Burger";
        public override bool IsServable => true;
        public override Color Color => new Color(0.88f, 0.63f, 0.3f);
        public override Dish AsDish() => dish;
        public override void Season() => dish = dish.Season();

        public void Initialize(Dish finishedDish) => dish = finishedDish;
    }
}
