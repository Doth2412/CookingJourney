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

        /// <summary>How many people would come on their own during the whole shift.</summary>
        public double Traffic { get; set; }

        /// <summary>The share of people who find the prices too high and leave.</summary>
        public double WalkOutChance { get; set; }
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

    /// <summary>Runs one service: customers arrive, look at the prices, wait, and get served or leave.</summary>
    public sealed class ServiceShift
    {
        private readonly ShiftPlan plan;
        private readonly Random random;
        private readonly DayLedger ledger;
        private readonly CustomerOrder[] spots;
        private readonly CustomerFlow flow;

        public ServiceShift(ShiftPlan plan, DayLedger ledger, Random random)
        {
            this.plan = plan;
            this.ledger = ledger;
            this.random = random;
            spots = new CustomerOrder[plan.Spots];
            flow = new CustomerFlow(plan, random);
        }

        public PerfectStreak Streak { get; } = new PerfectStreak();
        public float ElapsedSeconds { get; private set; }
        public float SecondsLeft => Math.Max(0f, plan.DurationSeconds - ElapsedSeconds);
        public bool IsAcceptingCustomers => flow.IsOpenAt(ElapsedSeconds);
        public bool IsFinished => !IsAcceptingCustomers && !Orders.Any();
        public IEnumerable<CustomerOrder> Orders => spots.Where(order => order != null);

        public event Action<CustomerOrder> OrderPlaced;
        public event Action<CustomerOrder, Sale, FoodGrade> OrderServed;
        public event Action<CustomerOrder> DishRefused;
        public event Action<CustomerOrder> CustomerLeft;

        /// <summary>Someone saw the prices and left without ordering.</summary>
        public event Action<CustomerProfile> CustomerPutOff;

        public void Tick(float deltaSeconds)
        {
            ElapsedSeconds += deltaSeconds;
            while (flow.Next(ElapsedSeconds, Orders.Count()) is CustomerProfile customer) Welcome(customer);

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

        private void Welcome(CustomerProfile customer)
        {
            bool minds = !customer.FixedPrice.HasValue && random.NextDouble() < plan.WalkOutChance;
            if (minds) PutOff(customer);
            else AdmitGroup(customer);
        }

        private void PutOff(CustomerProfile customer)
        {
            for (int i = 0; i < customer.GroupSize; i++)
            {
                ledger.RecordPutOffCustomer();
                CustomerPutOff?.Invoke(customer);
            }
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

        private Recipe PickRecipe() => random.Pick(plan.Menu, plan.Appetite);
    }
}
