using System;
using System.Collections.Generic;

namespace CookingJourney.Core
{
    /// <summary>One chapter: a creditor, a bigger restaurant, a new verb and the content that comes with them.</summary>
    public sealed class Act
    {
        public string Title { get; set; }
        public string Creditor { get; set; }
        public double Debt { get; set; }
        public double DailyBill { get; set; }
        public string BillName { get; set; }

        /// <summary>Explains the new verb. Shown when the act starts.</summary>
        public string Tutorial { get; set; }

        public Letter Opening { get; set; }

        /// <summary>What reaching this act changes, on top of everything before it.</summary>
        public IReadOnlyList<Action<RestaurantStats>> Effects { get; set; } = new Action<RestaurantStats>[0];

        public IReadOnlyList<Ingredient> Ingredients { get; set; } = new Ingredient[0];
        public IReadOnlyList<Recipe> Recipes { get; set; } = new Recipe[0];
        public IReadOnlyList<Upgrade> Upgrades { get; set; } = new Upgrade[0];
        public IReadOnlyList<CustomerProfile> Customers { get; set; } = new CustomerProfile[0];

        /// <summary>What the regular says when served. One line per visit.</summary>
        public IReadOnlyList<string> RegularLines { get; set; } = new string[0];
    }
}
