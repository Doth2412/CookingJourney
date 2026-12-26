using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>The dishes on sale and how much they cost.</summary>
    public sealed class MenuBoard
    {
        private readonly IReadOnlyList<Recipe> recipes;
        private readonly IReadOnlyList<PriceTier> tiers;
        private readonly UpgradeShop shop;
        private readonly double basePrice;
        private readonly List<string> selected;
        private readonly HashSet<string> knownRecipes;

        public MenuBoard(IReadOnlyList<Recipe> recipes, IReadOnlyList<PriceTier> tiers, UpgradeShop shop,
            double basePrice, IEnumerable<string> selected, int tierIndex)
        {
            this.recipes = recipes;
            this.tiers = tiers;
            this.shop = shop;
            this.basePrice = basePrice;
            this.selected = selected.ToList();
            TierIndex = tierIndex;
            knownRecipes = new HashSet<string>(shop.Stats.UnlockedRecipes);
            shop.StatsChanged += AddNewRecipes;
        }

        public int TierIndex { get; private set; }
        public PriceTier Tier => tiers[TierIndex];
        public IReadOnlyList<PriceTier> Tiers => tiers;
        public IReadOnlyList<Recipe> Selected => recipes.Where(IsSelected).ToArray();
        public IEnumerable<Recipe> Unlocked => recipes.Where(recipe => shop.Stats.UnlockedRecipes.Contains(recipe.Id));
        public int Slots => shop.Stats.MenuSlots;
        public event Action Changed;

        public bool IsSelected(Recipe recipe) => selected.Contains(recipe.Id);
        public Recipe Find(string recipeId) => recipes.First(recipe => recipe.Id == recipeId);
        public double PriceOf(Recipe recipe) => basePrice * recipe.PriceFactor * shop.Stats.ValueFactor * Tier.PriceFactor;

        /// <summary>Adds or removes a dish. The menu always keeps at least one.</summary>
        public bool TryToggle(Recipe recipe)
        {
            if (IsSelected(recipe))
            {
                if (selected.Count == 1) return false;
                selected.Remove(recipe.Id);
            }
            else
            {
                if (selected.Count >= Slots || !Unlocked.Contains(recipe)) return false;
                selected.Add(recipe.Id);
            }
            Changed?.Invoke();
            return true;
        }

        /// <summary>Puts a dish that was just unlocked on sale when a slot is free, so the upgrade shows at once.</summary>
        private void AddNewRecipes()
        {
            foreach (Recipe recipe in Unlocked.Where(recipe => knownRecipes.Add(recipe.Id)).ToArray())
                if (selected.Count < Slots) TryToggle(recipe);
        }

        public void SetTier(int index)
        {
            TierIndex = Math.Max(0, Math.Min(tiers.Count - 1, index));
            Changed?.Invoke();
        }
    }
}
