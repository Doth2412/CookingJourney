using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Decides who comes through the door and when. Nobody knows in advance how many it will be.</summary>
    public sealed class CustomerFlow
    {
        private const float FirstArrival = 2;

        /// <summary>With fewer orders than this, the next customer comes early, so a fast cook sells more.</summary>
        private const int QuietOrders = 2;
        private const float QuietShare = 0.25f;
        private const float ShortestQuietGap = 2.5f;

        private readonly ShiftPlan plan;
        private readonly Random random;
        private readonly Queue<(float seconds, CustomerProfile customer)> regulars;
        private readonly float usualGap;
        private float lastArrival;
        private float nextArrival = FirstArrival;

        public CustomerFlow(ShiftPlan plan, Random random)
        {
            this.plan = plan;
            this.random = random;
            usualGap = plan.DurationSeconds / (float)Math.Max(1, plan.Traffic);
            const float latestShare = 0.8f;
            regulars = new Queue<(float, CustomerProfile)>(plan.Regulars
                .Select(customer => (FirstArrival + (float)random.NextDouble() * (plan.DurationSeconds * latestShare - FirstArrival), customer))
                .OrderBy(arrival => arrival.Item1));
        }

        public bool IsOpenAt(float seconds) => seconds < plan.DurationSeconds && (regulars.Count > 0 || plan.RandomCustomers.Count > 0);

        /// <summary>The next customer who is due, or null. Ask again until there is none.</summary>
        public CustomerProfile Next(float seconds, int openOrders)
        {
            if (!IsOpenAt(seconds)) return null;
            if (regulars.Count > 0 && regulars.Peek().seconds <= seconds) return regulars.Dequeue().customer;
            if (plan.RandomCustomers.Count == 0 || !IsDue(seconds, openOrders)) return null;

            CustomerProfile customer = random.Pick(plan.RandomCustomers, option => option.SpawnWeight);
            lastArrival = seconds;
            nextArrival = seconds + usualGap * customer.GroupSize * (0.5f + (float)random.NextDouble()) / RushAt(seconds);
            return customer;
        }

        private bool IsDue(float seconds, int openOrders) => seconds >= nextArrival ||
            (openOrders < QuietOrders && lastArrival > 0 && seconds - lastArrival >= Math.Max(ShortestQuietGap, usualGap * QuietShare));

        /// <summary>Lunch and dinner are busy, the time around them is not. The average is one.</summary>
        private float RushAt(float seconds) => 1 - 0.45f * (float)Math.Cos(4 * Math.PI * seconds / plan.DurationSeconds);
    }
}
