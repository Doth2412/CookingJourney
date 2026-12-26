using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>A dish on the menu. Ingredients are listed from bottom to top.</summary>
    public sealed class Recipe
    {
        public string Id { get; }
        public string Name { get; }
        public double PriceFactor { get; }
        public IReadOnlyList<string> IngredientIds { get; }

        public Recipe(string id, string name, double priceFactor, params string[] ingredientIds)
        {
            Id = id;
            Name = name;
            PriceFactor = priceFactor;
            IngredientIds = ingredientIds;
        }

        /// <summary>Only the contents matter, not the order they were stacked in.</summary>
        public bool Matches(Dish dish) =>
            dish.Portions.Select(portion => portion.IngredientId).OrderBy(id => id)
                .SequenceEqual(IngredientIds.OrderBy(id => id));
    }
}
