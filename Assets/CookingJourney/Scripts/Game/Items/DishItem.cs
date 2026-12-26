using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>A finished burger.</summary>
    public sealed class DishItem : CarriedItem
    {
        private Dish dish;

        public override string DisplayName => "Burger";
        public override bool IsServable => true;
        public override Dish AsDish() => dish;

        public void Initialize(Dish finishedDish) => dish = finishedDish;
    }
}
