using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>What the shift needs to know about the day, fixed when the bell rings.</summary>
    public sealed class ShiftPlan
    {
        public float DurationSeconds { get; set; }
        public int Spots { get; set; }
        public int CustomerCount { get; set; }
        public float PatienceFactor { get; set; } = 1;
        public double TipFactor { get; set; } = 1;
        public IReadOnlyList<Recipe> Menu { get; set; }
        public IReadOnlyList<CustomerProfile> RandomCustomers { get; set; }

        /// <summary>Customers who come exactly once every day.</summary>
        public IReadOnlyList<CustomerProfile> Regulars { get; set; }
        public Func<string, Recipe> FindRecipe { get; set; }
        public Func<Recipe, double> PriceOf { get; set; }
        public Func<Recipe, double> Appetite { get; set; } = recipe => 1;
    }

    /// <summary>Runs one service: customers arrive, wait, and get served or leave.</summary>
    public sealed class ServiceShift
    {
        /// <summary>With fewer customers than this, the next one comes early.</summary>
        private const int QuietCustomers = 2;
        private const float QuietGapSeconds = 4;

        private readonly ShiftPlan plan;
        private readonly Random random;
        private readonly DayLedger ledger;
        private readonly CustomerOrder[] spots;
        private readonly Queue<Arrival> arrivals;
        private float lastArrivalSeconds;

        public ServiceShift(ShiftPlan plan, DayLedger ledger, Random random)
        {
            this.plan = plan;
            this.ledger = ledger;
            this.random = random;
            spots = new CustomerOrder[plan.Spots];
            arrivals = new Queue<Arrival>(ScheduleArrivals());
        }

        public PerfectStreak Streak { get; } = new PerfectStreak();
        public float ElapsedSeconds { get; private set; }
        public float SecondsLeft => Math.Max(0f, plan.DurationSeconds - ElapsedSeconds);
        public bool IsAcceptingCustomers => SecondsLeft > 0 && arrivals.Count > 0;
        public bool IsFinished => !IsAcceptingCustomers && !Orders.Any();
        public IEnumerable<CustomerOrder> Orders => spots.Where(order => order != null);

        /// <summary>Fast cooks get the same customers sooner, so nobody stands around waiting.</summary>
        private bool IsNextCustomerDue => arrivals.Peek().Seconds <= ElapsedSeconds ||
            (Orders.Count() < QuietCustomers && ElapsedSeconds - lastArrivalSeconds >= QuietGapSeconds);

        public event Action<CustomerOrder> OrderPlaced;
        public event Action<CustomerOrder, Sale, FoodGrade> OrderServed;
        public event Action<CustomerOrder> DishRefused;
        public event Action<CustomerOrder> CustomerLeft;

        public void Tick(float deltaSeconds)
        {
            ElapsedSeconds += deltaSeconds;
            while (IsAcceptingCustomers && IsNextCustomerDue)
            {
                lastArrivalSeconds = ElapsedSeconds;
                AdmitGroup(arrivals.Dequeue().Customer);
            }

            foreach (CustomerOrder order in Orders.ToArray())
            {
                order.Wait(deltaSeconds);
                if (order.HasRunOut) Dismiss(order);
            }
        }

        /// <summary>Returns false when the customer hands the dish back.</summary>
        public bool TryServe(CustomerOrder order, Dish dish)
        {
            if (spots[order.Spot] != order || order.IsBlocked) return false;

            FoodGrade grade = order.Judge(dish);
            if (grade == FoodGrade.Rejected)
            {
                Streak.Break();
                DishRefused?.Invoke(order);
                return false;
            }

            Sale sale = SaleCalculator.Calculate(order.Price, grade, order.PatienceLeft,
                order.Customer.FastTipRate, Streak.Bonus, plan.TipFactor);
            if (order.Customer.FixedPrice.HasValue) sale = new Sale(order.Price, 0);

            Streak.Register(grade);
            ledger.RecordSale(sale, grade);
            spots[order.Spot] = null;
            OrderServed?.Invoke(order, sale, grade);
            return true;
        }

        private void Dismiss(CustomerOrder order)
        {
            spots[order.Spot] = null;
            Streak.Break();
            ledger.RecordLostCustomer();
            CustomerLeft?.Invoke(order);
        }

        private void AdmitGroup(CustomerProfile customer)
        {
            Recipe recipe = customer.FixedRecipeId != null ? plan.FindRecipe(customer.FixedRecipeId) : PickRecipe();
            for (int i = 0; i < customer.GroupSize; i++) Admit(customer, recipe);
        }

        private void Admit(CustomerProfile customer, Recipe recipe)
        {
            int spot = Array.IndexOf(spots, null);
            if (spot < 0)
            {
                ledger.RecordLostCustomer();
                return;
            }

            double price = customer.FixedPrice ?? plan.PriceOf(recipe) * customer.PriceFactor;
            var order = new CustomerOrder(customer, recipe, price, spot, plan.PatienceFactor);
            spots[spot] = order;
            OrderPlaced?.Invoke(order);
        }

        /// <summary>Spreads arrivals over the shift, leaving time at the end to finish the last ones.</summary>
        private IEnumerable<Arrival> ScheduleArrivals()
        {
            const float firstArrival = 2f;
            const float lastArrivalShare = 0.92f;
            const float jitter = 0.35f;

            List<CustomerProfile> customers = plan.Regulars.ToList();
            while (customers.Sum(customer => customer.GroupSize) < plan.CustomerCount) customers.Insert(random.Next(customers.Count + 1), PickRandomCustomer());

            float gap = (plan.DurationSeconds * lastArrivalShare - firstArrival) / customers.Count;
            return customers.Select((customer, index) =>
            {
                float offset = index == 0 ? 0 : ((float)random.NextDouble() - 0.5f) * 2 * jitter;
                return new Arrival(firstArrival + (index + offset) * gap, customer);
            }).ToArray();
        }

        private CustomerProfile PickRandomCustomer() => Pick(plan.RandomCustomers, customer => customer.SpawnWeight);

        private Recipe PickRecipe() => Pick(plan.Menu, plan.Appetite);

        private T Pick<T>(IReadOnlyList<T> options, Func<T, double> weightOf)
        {
            double roll = random.NextDouble() * options.Sum(weightOf);
            foreach (T option in options)
            {
                roll -= weightOf(option);
                if (roll <= 0) return option;
            }
            return options[options.Count - 1];
        }

        private readonly struct Arrival
        {
            public float Seconds { get; }
            public CustomerProfile Customer { get; }

            public Arrival(float seconds, CustomerProfile customer)
            {
                Seconds = seconds;
                Customer = customer;
            }
        }
    }
}
