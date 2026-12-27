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
            Campaign = new Campaign(content, Debt, save);
            Shop = new UpgradeShop(Wallet, content, Campaign, save.Upgrades);
            Menu = new MenuBoard(content.Recipes, content.PriceTiers, Shop, content.BasePrice, save.Menu, save.PriceTier);
            Pantry = new Pantry(content.Ingredients, Shop, Wallet, Debt, save.Stock.ToDictionary(item => item.Id, item => item.Count));
            Reputation = new Reputation(save.Rating);
            Day = new DayCycle(content, Campaign, Shop, Menu, Pantry, Wallet, Debt, Reputation, random, save.Day, save.Forecast,
                save.ServedYesterday);
            Campaign.CurrentDay = () => Day.Day;
            Records = new Records(save.TotalServed, save.TotalPerfect, save.TotalEarned);
            Day.PhaseChanged += phase =>
            {
                if (phase == DayPhase.Management) Records.Add(Day.Yesterday);
            };
        }

        public GameContent Content { get; }
        public Wallet Wallet { get; }
        public Debt Debt { get; }
        public Campaign Campaign { get; }
        public UpgradeShop Shop { get; }
        public MenuBoard Menu { get; }
        public Pantry Pantry { get; }
        public Reputation Reputation { get; }
        public DayCycle Day { get; }
        public Records Records { get; }

        public SaveData Capture() => new SaveData
        {
            Version = SaveData.CurrentVersion,
            Day = Day.Day,
            Act = Campaign.ActIndex,
            ActStartDay = Campaign.ActStartDay,
            EndlessLevel = Campaign.EndlessLevel,
            Ending = Campaign.Ending,
            TotalServed = Records.Served,
            TotalPerfect = Records.Perfect,
            TotalEarned = Records.Earned,
            Money = Wallet.Balance,
            Debt = Debt.Remaining,
            Forecast = Day.Forecast.Id,
            PriceTier = Menu.TierIndex,
            Rating = Reputation.Stars,
            ServedYesterday = Day.ServedYesterday,
            Upgrades = Shop.OwnedIds.ToArray(),
            Menu = Menu.Selected.Select(recipe => recipe.Id).ToArray(),
            Stock = Pantry.Stock.Select(entry => new StockItem { Id = entry.Key, Count = entry.Value }).ToArray()
        };
    }
}
