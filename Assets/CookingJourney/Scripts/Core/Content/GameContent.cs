using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>All the data of the game. The rules never mention a specific dish or upgrade.</summary>
    public sealed class GameContent
    {
        public IReadOnlyList<Act> Acts { get; set; }
        public EndlessContent Endless { get; set; }
        public IReadOnlyList<PriceTier> PriceTiers { get; set; }

        /// <summary>The first forecast is the quiet day.</summary>
        public IReadOnlyList<Forecast> Forecasts { get; set; }

        public string StartingRecipeId { get; set; }
        public int StartingTier { get; set; }
        public double BasePrice { get; set; }

        /// <summary>People who come on a normal day to a three-star restaurant without upgrades.</summary>
        public double BaseCustomers { get; set; }
        public double StartingMoney { get; set; }
        public float ServiceSeconds { get; set; }
        public int QuietDays { get; set; }

        /// <summary>The day of an act after which the creditor starts to lower the debt.</summary>
        public int PatienceOfCreditor { get; set; }
        public IReadOnlyDictionary<string, int> StartingStock { get; set; }

        public IEnumerable<Ingredient> Ingredients => Acts.SelectMany(act => act.Ingredients);
        public IReadOnlyList<Recipe> Recipes => Acts.SelectMany(act => act.Recipes).ToArray();

        public SaveData NewGame() => new SaveData
        {
            Version = SaveData.CurrentVersion,
            Day = 1,
            ActStartDay = 1,
            Money = StartingMoney,
            Debt = Acts[0].Debt,
            Forecast = Forecasts[0].Id,
            PriceTier = StartingTier,
            Rating = Reputation.StartingStars,
            Upgrades = new string[0],
            Menu = new[] { StartingRecipeId },
            Stock = StartingStock.Select(entry => new StockItem { Id = entry.Key, Count = entry.Value }).ToArray()
        };
    }

    /// <summary>Content that never runs out, for players who keep the recipe.</summary>
    public sealed class EndlessContent
    {
        public Func<int, double> DebtAt { get; set; }
        public Func<int, string> CreditorName { get; set; }
        public Func<UpgradeBranch, int, Upgrade> UpgradeAt { get; set; }
    }
}
