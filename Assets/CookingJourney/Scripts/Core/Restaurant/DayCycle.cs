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
        private readonly Campaign campaign;
        private readonly UpgradeShop shop;
        private readonly MenuBoard menu;
        private readonly Pantry pantry;
        private readonly Wallet wallet;
        private readonly Debt debt;
        private readonly Random random;

        public DayCycle(GameContent content, Campaign campaign, UpgradeShop shop, MenuBoard menu, Pantry pantry, Wallet wallet, Debt debt,
            Random random, int day, string forecastId)
        {
            this.content = content;
            this.campaign = campaign;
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
        public AutoKitchen Machines { get; private set; }
        public DayLedger Ledger { get; private set; } = new DayLedger();
        public DayLedger Yesterday { get; private set; }

        /// <summary>An accessibility option: customers wait longer.</summary>
        public float PatienceSetting { get; set; } = 1;

        public event Action<DayPhase> PhaseChanged;

        public int ExpectedCustomers
        {
            get
            {
                if (campaign.IsEpilogue) return 1;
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
            ShiftPlan plan = campaign.IsEpilogue ? CreateEpiloguePlan() : CreatePlan();
            Shift = new ServiceShift(plan, Ledger, random);
            Machines = new AutoKitchen(Shift, shop.Stats, Forecast.OutageSeconds, plan.DurationSeconds, UseIngredients, random);
            Shift.OrderServed += (order, sale, grade) => wallet.Earn(sale.Total);
            EnterPhase(DayPhase.Service);
        }

        public void Tick(float deltaSeconds)
        {
            if (Phase != DayPhase.Service) return;
            Shift.Tick(deltaSeconds);
            Machines.Tick(deltaSeconds);
            if (Shift.IsFinished) CloseDay();
        }

        private void CloseDay()
        {
            PayBill();
            pantry.SpoilOvernight();
            Yesterday = Ledger;
            Ledger = new DayLedger();
            Day++;
            if (!campaign.IsEpilogue) debt.Forgive(ForgivenessToday());
            Forecast = PickForecast();
            bool wasEpilogue = campaign.IsEpilogue;
            EnterPhase(DayPhase.Management);
            if (wasEpilogue) campaign.FinishEpilogue();
        }

        private void PayBill()
        {
            if (campaign.IsEpilogue) return;
            debt.Charge(campaign.Act.DailyBill);
            Ledger.RecordBill(campaign.Act.DailyBill);
        }

        private void UseIngredients(Recipe recipe)
        {
            foreach (string id in recipe.IngredientIds) pantry.Take(id, Forecast.IngredientCostFactor);
        }

        /// <summary>The creditor gives up a little every day, down to half of the original debt.</summary>
        private double ForgivenessToday()
        {
            const double dailyShare = 0.05;
            const int maxDays = 10;
            int daysOver = Day - campaign.ActStartDay + 1 - content.PatienceOfCreditor;
            return daysOver > 0 && daysOver <= maxDays ? campaign.OriginalDebt * dailyShare : 0;
        }

        private Forecast PickForecast()
        {
            if (Day <= content.QuietDays || random.Next(3) == 0) return content.Forecasts[0];
            return content.Forecasts[1 + random.Next(content.Forecasts.Count - 1)];
        }

        private ShiftPlan CreatePlan() => new ShiftPlan
        {
            DurationSeconds = content.ServiceSeconds,
            Spots = shop.Stats.Spots,
            CustomerCount = ExpectedCustomers,
            PatienceFactor = shop.Stats.PatienceFactor * Forecast.PatienceFactor * PatienceSetting,
            TipFactor = Forecast.TipFactor,
            Menu = menu.Selected,
            RandomCustomers = Customers.Where(customer => customer.SpawnWeight > 0).ToArray(),
            Regulars = Regulars,
            FindRecipe = menu.Find,
            PriceOf = menu.PriceOf,
            Appetite = Forecast.Appetite
        };

        /// <summary>One old friend, one burger and all the time in the world.</summary>
        private ShiftPlan CreateEpiloguePlan() => new ShiftPlan
        {
            DurationSeconds = 10,
            Spots = 1,
            CustomerCount = 1,
            PatienceFactor = 10000,
            Menu = menu.Selected,
            RandomCustomers = new CustomerProfile[0],
            Regulars = Regulars,
            FindRecipe = menu.Find,
            PriceOf = menu.PriceOf
        };

        private IEnumerable<CustomerProfile> Customers => campaign.ReachedActs.SelectMany(act => act.Customers);
        private CustomerProfile[] Regulars => Customers.Where(customer => customer.SpawnWeight <= 0).ToArray();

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
