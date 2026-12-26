using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Stock of ingredients. Running out is expensive but never blocks the player.</summary>
    public sealed class Pantry
    {
        private const double RushDeliveryFactor = 3;
        private const double SpoiledShare = 0.5;

        private readonly IReadOnlyDictionary<string, Ingredient> ingredients;
        private readonly Dictionary<string, int> stock;
        private readonly UpgradeShop shop;
        private readonly Wallet wallet;
        private readonly Debt debt;

        public Pantry(IEnumerable<Ingredient> ingredients, UpgradeShop shop, Wallet wallet, Debt debt,
            IReadOnlyDictionary<string, int> stock)
        {
            this.ingredients = ingredients.ToDictionary(ingredient => ingredient.Id);
            this.shop = shop;
            this.wallet = wallet;
            this.debt = debt;
            this.stock = this.ingredients.Keys.ToDictionary(id => id, id => stock.TryGetValue(id, out int count) ? count : 0);
        }

        public IReadOnlyDictionary<string, int> Stock => stock;
        public event Action Changed;

        /// <summary>Raised with the cost whenever ingredients are paid for.</summary>
        public event Action<double> Paid;

        public Ingredient Find(string id) => ingredients[id];
        public int Count(string id) => stock[id];
        public double CostOf(string id, double marketFactor) => ingredients[id].BaseCost * shop.Stats.ValueFactor * marketFactor;
        public double CostOf(IReadOnlyDictionary<string, int> plan, double marketFactor) =>
            plan.Sum(entry => CostOf(entry.Key, marketFactor) * entry.Value);

        /// <summary>Takes one unit, ordering a rush delivery when there is none left.</summary>
        public Ingredient Take(string id, double marketFactor)
        {
            if (stock[id] > 0) stock[id]--;
            else
            {
                double cost = CostOf(id, marketFactor) * RushDeliveryFactor;
                debt.Charge(cost);
                Paid?.Invoke(cost);
            }
            Changed?.Invoke();
            return ingredients[id];
        }

        public void Return(string id)
        {
            stock[id]++;
            Changed?.Invoke();
        }

        /// <summary>What is missing to cook every dish for the expected customers.</summary>
        public IReadOnlyDictionary<string, int> PlanRestock(IReadOnlyList<Recipe> menu, int customers)
        {
            const double safetyMargin = 1.25;
            int dishesPerRecipe = (int)Math.Ceiling(customers * safetyMargin / menu.Count);
            return menu.SelectMany(recipe => recipe.IngredientIds)
                .GroupBy(id => id)
                .ToDictionary(group => group.Key, group => Math.Max(0, group.Count() * dishesPerRecipe - stock[group.Key]))
                .Where(entry => entry.Value > 0)
                .ToDictionary(entry => entry.Key, entry => entry.Value);
        }

        public bool TryBuy(IReadOnlyDictionary<string, int> plan, double marketFactor)
        {
            double cost = CostOf(plan, marketFactor);
            if (!wallet.TrySpend(cost)) return false;
            foreach (KeyValuePair<string, int> entry in plan) stock[entry.Key] += entry.Value;
            Paid?.Invoke(cost);
            Changed?.Invoke();
            return true;
        }

        public void SpoilOvernight()
        {
            if (shop.Stats.KeepsFoodFresh) return;
            foreach (string id in stock.Keys.ToArray()) stock[id] -= (int)(stock[id] * SpoiledShare);
            Changed?.Invoke();
        }
    }
}
