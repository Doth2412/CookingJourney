using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>One finished part of a dish.</summary>
    public readonly struct FoodPortion
    {
        public string IngredientId { get; }
        public FoodGrade Grade { get; }

        public FoodPortion(string ingredientId, FoodGrade grade)
        {
            IngredientId = ingredientId;
            Grade = grade;
        }
    }

    /// <summary>A dish ready to serve. The worst portion decides its grade.</summary>
    public sealed class Dish
    {
        public IReadOnlyList<FoodPortion> Portions { get; }
        public FoodGrade Grade => Portions.Count == 0 ? FoodGrade.Rejected : Portions.Min(portion => portion.Grade);

        public bool CanSeason => Grade == FoodGrade.Okay;

        public Dish(IEnumerable<FoodPortion> portions) => Portions = portions.ToArray();

        /// <summary>The secret sauce turns an okay dish into a perfect one. It cannot save a bad one.</summary>
        public Dish Season() => CanSeason ? Of(Portions.Select(portion => portion.IngredientId), FoodGrade.Perfect) : this;

        public static Dish Of(IEnumerable<string> ingredientIds, FoodGrade grade) =>
            new Dish(ingredientIds.Select(id => new FoodPortion(id, grade)));
    }
}
