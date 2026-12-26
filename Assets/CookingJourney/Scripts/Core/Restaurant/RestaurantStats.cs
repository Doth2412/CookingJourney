using System.Collections.Generic;

namespace CookingJourney.Core
{
    /// <summary>What the player can hold instead of an empty hand.</summary>
    public enum ToolKind { Hand, PattyGun, SauceHose, GravityGlove }

    /// <summary>Everything acts and upgrades can change. Rebuilt from scratch after each change.</summary>
    public sealed class RestaurantStats
    {
        public double ValueFactor { get; set; } = 1;
        public double DemandFactor { get; set; } = 1;
        public float PatienceFactor { get; set; } = 1;
        public int Spots { get; set; } = 4;
        public int MenuSlots { get; set; } = 2;
        public HashSet<string> UnlockedRecipes { get; } = new HashSet<string>();

        public int GriddleSlots { get; set; } = 2;
        public int FlipWidth { get; set; } = 1;
        public float CookSpeed { get; set; } = 1;
        public bool NeverBurns { get; set; }
        public bool KeepsFoodFresh { get; set; }

        public float WalkSpeed { get; set; } = 3.5f;
        public int HandSize { get; set; } = 1;
        public bool CanThrow { get; set; }
        public bool CanSeason { get; set; }
        public bool AssemblesBurgers { get; set; }
        public HashSet<ToolKind> Tools { get; } = new HashSet<ToolKind> { ToolKind.Hand };

        public List<MachineSpec> Machines { get; } = new List<MachineSpec>();
        public float MachineSpeed { get; set; } = 1;
    }
}
