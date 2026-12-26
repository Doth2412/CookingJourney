using System;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Wires the rules together for one save. Contains no rules of its own.</summary>
    public sealed class GameSession
    {
        public GameSession(GameContent content, SaveData save, Random random)
        {
            Content = content;
            Wallet = new Wallet(save.Money);
            Debt = new Debt(Wallet, save.Debt);
            Shop = new UpgradeShop(Wallet, content.Upgrades, content.StartingRecipeId, save.Upgrades);
            Menu = new MenuBoard(content.Recipes, content.PriceTiers, Shop, content.BasePrice, save.Menu, save.PriceTier);
            Pantry = new Pantry(content.Ingredients, Shop, Wallet, Debt, save.Stock.ToDictionary(item => item.Id, item => item.Count));
            Day = new DayCycle(content, Shop, Menu, Pantry, Wallet, Debt, random, save.Day, save.Forecast);
        }

        public GameContent Content { get; }
        public Wallet Wallet { get; }
        public Debt Debt { get; }
        public UpgradeShop Shop { get; }
        public MenuBoard Menu { get; }
        public Pantry Pantry { get; }
        public DayCycle Day { get; }

        public SaveData Capture() => new SaveData
        {
            Version = SaveData.CurrentVersion,
            Day = Day.Day,
            Money = Wallet.Balance,
            Debt = Debt.Remaining,
            Forecast = Day.Forecast.Id,
            PriceTier = Menu.TierIndex,
            Upgrades = Shop.OwnedIds.ToArray(),
            Menu = Menu.Selected.Select(recipe => recipe.Id).ToArray(),
            Stock = Pantry.Stock.Select(entry => new StockItem { Id = entry.Key, Count = entry.Value }).ToArray()
        };
    }
}
