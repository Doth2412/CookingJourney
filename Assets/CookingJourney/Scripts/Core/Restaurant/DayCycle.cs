using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    public enum DayPhase { Management, Prep, Service }

    /// <summary>Moves the restaurant through management, prep and service, then on to the next day.</summary>
    public sealed class DayCycle
    {
        private readonly GameContent content;
        private readonly UpgradeShop shop;
        private readonly MenuBoard menu;
        private readonly Pantry pantry;
        private readonly Wallet wallet;
        private readonly Debt debt;
        private readonly Random random;

        public DayCycle(GameContent content, UpgradeShop shop, MenuBoard menu, Pantry pantry, Wallet wallet, Debt debt,
            Random random, int day, string forecastId)
        {
            this.content = content;
            this.shop = shop;
            this.menu = menu;
            this.pantry = pantry;
            this.wallet = wallet;
            this.debt = debt;
            this.random = random;
            Day = day;
            Forecast = content.Forecasts.FirstOrDefault(forecast => forecast.Id == forecastId) ?? content.Forecasts[0];
            pantry.Paid += cost => Ledger.RecordIngredients(cost);
        }

        public int Day { get; private set; }
        public DayPhase Phase { get; private set; } = DayPhase.Management;
        public Forecast Forecast { get; private set; }
        public ServiceShift Shift { get; private set; }
        public DayLedger Ledger { get; private set; } = new DayLedger();
        public DayLedger Yesterday { get; private set; }

        public event Action<DayPhase> PhaseChanged;

        public int ExpectedCustomers
        {
            get
            {
                double tierDemand = menu.Tier.DemandFactor;
                if (Forecast.IgnoresHighPrices) tierDemand = Math.Max(1, tierDemand);
                double demand = content.BaseCustomers * shop.Stats.DemandFactor * tierDemand * Forecast.DemandFactor;
                return Math.Max(1, (int)Math.Round(demand));
            }
        }

        public IReadOnlyDictionary<string, int> RestockPlan => pantry.PlanRestock(menu.Selected, ExpectedCustomers);

        public void OpenKitchen()
        {
            RequirePhase(DayPhase.Management);
            EnterPhase(DayPhase.Prep);
        }

        public void StartService()
        {
            RequirePhase(DayPhase.Prep);
            Shift = new ServiceShift(CreatePlan(), Ledger, random);
            Shift.OrderServed += (order, sale, grade) => wallet.Earn(sale.Total);
            EnterPhase(DayPhase.Service);
        }

        public void Tick(float deltaSeconds)
        {
            if (Phase != DayPhase.Service) return;
            Shift.Tick(deltaSeconds);
            if (Shift.IsFinished) CloseDay();
        }

        private void CloseDay()
        {
            debt.Charge(content.DailyBill);
            Ledger.RecordBill(content.DailyBill);
            pantry.SpoilOvernight();
            Yesterday = Ledger;
            Ledger = new DayLedger();
            Day++;
            if (Day > content.PatienceOfCreditor) debt.Forgive(ForgivenessToday());
            Forecast = PickForecast();
            EnterPhase(DayPhase.Management);
        }

        /// <summary>The creditor gives up a little every day, down to half of the original debt.</summary>
        private double ForgivenessToday()
        {
            const double dailyShare = 0.05;
            const int maxDays = 10;
            return Day - content.PatienceOfCreditor <= maxDays ? content.StartingDebt * dailyShare : 0;
        }

        private Forecast PickForecast()
        {
            if (Day <= content.QuietDays || random.Next(3) == 0) return content.Forecasts[0];
            return content.Forecasts[1 + random.Next(content.Forecasts.Count - 1)];
        }

        private ShiftPlan CreatePlan() => new ShiftPlan
        {
            DurationSeconds = content.ServiceSeconds,
            Spots = content.CounterSpots,
            CustomerCount = ExpectedCustomers,
            PatienceFactor = shop.Stats.PatienceFactor * Forecast.PatienceFactor,
            TipFactor = Forecast.TipFactor,
            Menu = menu.Selected,
            RandomCustomers = content.Customers.Where(customer => customer.SpawnWeight > 0).ToArray(),
            Regulars = content.Customers.Where(customer => customer.SpawnWeight <= 0).ToArray(),
            FindRecipe = menu.Find,
            PriceOf = menu.PriceOf
        };

        private void EnterPhase(DayPhase phase)
        {
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }

        private void RequirePhase(DayPhase expected)
        {
            if (Phase != expected) throw new InvalidOperationException($"Expected {expected} but the day is in {Phase}.");
        }
    }
}
