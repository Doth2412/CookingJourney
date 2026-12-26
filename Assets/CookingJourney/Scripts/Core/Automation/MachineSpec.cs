using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>A machine or helper that was bought. It cooks okay food, never perfect food.</summary>
    public sealed class MachineSpec
    {
        private readonly IReadOnlyList<string> recipeIds;

        public string Id { get; }
        public string Name { get; }
        public float SecondsPerDish { get; }

        /// <param name="recipeIds">What it can make. Leave empty for everything on the menu.</param>
        public MachineSpec(string id, string name, float secondsPerDish, params string[] recipeIds)
        {
            Id = id;
            Name = name;
            SecondsPerDish = secondsPerDish;
            this.recipeIds = recipeIds;
        }

        public bool CanMake(Recipe recipe) => recipeIds.Count == 0 || recipeIds.Contains(recipe.Id);
    }
}
