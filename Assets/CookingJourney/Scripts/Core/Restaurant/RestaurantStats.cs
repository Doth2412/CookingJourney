using System.Collections.Generic;

namespace CookingJourney.Core
{
    /// <summary>Everything upgrades can change. Rebuilt from scratch after each purchase.</summary>
    public sealed class RestaurantStats
    {
        public double ValueFactor { get; set; } = 1;
        public double DemandFactor { get; set; } = 1;
        public int GriddleSlots { get; set; } = 2;
        public int FlipWidth { get; set; } = 1;
        public float WalkSpeed { get; set; } = 3.5f;
        public int MenuSlots { get; set; } = 2;
        public float PatienceFactor { get; set; } = 1;
        public HashSet<string> UnlockedRecipes { get; } = new HashSet<string>();
    }
}
