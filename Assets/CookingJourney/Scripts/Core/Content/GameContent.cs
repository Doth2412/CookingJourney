using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>All the data of one act. The rules never mention a specific dish or upgrade.</summary>
    public sealed class GameContent
    {
        public IReadOnlyList<Ingredient> Ingredients { get; set; }
        public IReadOnlyList<Recipe> Recipes { get; set; }
        public IReadOnlyList<Upgrade> Upgrades { get; set; }
        public IReadOnlyList<PriceTier> PriceTiers { get; set; }
        public IReadOnlyList<CustomerProfile> Customers { get; set; }

        /// <summary>The first forecast is the quiet day.</summary>
        public IReadOnlyList<Forecast> Forecasts { get; set; }

        public string StartingRecipeId { get; set; }
        public int StartingTier { get; set; }
        public double BasePrice { get; set; }
        public double BaseCustomers { get; set; }
        public double StartingMoney { get; set; }
        public double StartingDebt { get; set; }
        public double DailyBill { get; set; }
        public float ServiceSeconds { get; set; }
        public int CounterSpots { get; set; }
        public int QuietDays { get; set; }

        /// <summary>The day after which the creditor starts to lower the debt.</summary>
        public int PatienceOfCreditor { get; set; }
        public IReadOnlyDictionary<string, int> StartingStock { get; set; }

        public SaveData NewGame() => new SaveData
        {
            Version = SaveData.CurrentVersion,
            Day = 1,
            Money = StartingMoney,
            Debt = StartingDebt,
            Forecast = Forecasts[0].Id,
            PriceTier = StartingTier,
            Upgrades = new string[0],
            Menu = new[] { StartingRecipeId },
            Stock = StartingStock.Select(entry => new StockItem { Id = entry.Key, Count = entry.Value }).ToArray()
        };
    }
}
