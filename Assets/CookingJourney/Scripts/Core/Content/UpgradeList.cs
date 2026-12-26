using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Turns a short table into the three upgrade branches of an act, with rising costs.</summary>
    internal sealed class UpgradeList
    {
        public const double ValueStep = 1.3;
        public const double DemandStep = 1.2;

        private readonly double growth;
        private readonly List<Upgrade> upgrades = new List<Upgrade>();

        public UpgradeList(double growth) => this.growth = growth;

        public UpgradeList Branch(UpgradeBranch branch, double firstCost,
            params (string id, string name, string description, Action<RestaurantStats>[] effects)[] steps)
        {
            upgrades.AddRange(steps.Select((step, level) => new Upgrade(step.id, branch, step.name, step.description,
                Math.Round(firstCost * Math.Pow(growth, level)), step.effects.Append(StepOf(branch)).ToArray())));
            return this;
        }

        public Upgrade[] ToArray() => upgrades.ToArray();

        /// <summary>Every menu step raises prices and every shop step brings more people.</summary>
        private static Action<RestaurantStats> StepOf(UpgradeBranch branch)
        {
            switch (branch)
            {
                case UpgradeBranch.Menu: return Effects.Value(ValueStep);
                case UpgradeBranch.Shop: return Effects.Demand(DemandStep);
                default: return stats => { };
            }
        }
    }
}
