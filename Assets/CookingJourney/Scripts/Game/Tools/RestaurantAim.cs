using System;
using System.Linq;

namespace CookingJourney.Game
{
    /// <summary>Picks one kind of station near the centre of the view.</summary>
    public sealed class RestaurantAim<T> where T : Interactable
    {
        private readonly FoodThrower thrower;
        private readonly float angle;
        private readonly float range;

        public RestaurantAim(FoodThrower thrower, float angle, float range)
        {
            this.thrower = thrower;
            this.angle = angle;
            this.range = range;
        }

        public T Find(Func<T, bool> isWanted) => thrower.InView<T>(angle, range).FirstOrDefault(isWanted);
    }
}
