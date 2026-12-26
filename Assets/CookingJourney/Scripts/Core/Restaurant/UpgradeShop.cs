using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Sells upgrades. Each branch is bought in order.</summary>
    public sealed class UpgradeShop
    {
        private readonly Wallet wallet;
        private readonly IReadOnlyList<Upgrade> upgrades;
        private readonly HashSet<string> owned;
        private readonly string startingRecipeId;

        public UpgradeShop(Wallet wallet, IReadOnlyList<Upgrade> upgrades, string startingRecipeId, IEnumerable<string> owned)
        {
            this.wallet = wallet;
            this.upgrades = upgrades;
            this.startingRecipeId = startingRecipeId;
            this.owned = new HashSet<string>(owned);
            RebuildStats();
        }

        public RestaurantStats Stats { get; private set; }
        public IEnumerable<string> OwnedIds => owned;
        public event Action Purchased;

        public bool IsOwned(Upgrade upgrade) => IsOwned(upgrade.Id);
        public bool IsOwned(string upgradeId) => owned.Contains(upgradeId);
        public IEnumerable<Upgrade> InBranch(UpgradeBranch branch) => upgrades.Where(upgrade => upgrade.Branch == branch);
        public Upgrade NextIn(UpgradeBranch branch) => InBranch(branch).FirstOrDefault(upgrade => !IsOwned(upgrade));
        public bool CanBuy(Upgrade upgrade) => upgrade == NextIn(upgrade.Branch) && wallet.CanAfford(upgrade.Cost);

        public bool TryBuy(Upgrade upgrade)
        {
            if (!CanBuy(upgrade) || !wallet.TrySpend(upgrade.Cost)) return false;
            owned.Add(upgrade.Id);
            RebuildStats();
            Purchased?.Invoke();
            return true;
        }

        private void RebuildStats()
        {
            var stats = new RestaurantStats();
            stats.UnlockedRecipes.Add(startingRecipeId);
            foreach (Upgrade upgrade in upgrades.Where(IsOwned)) upgrade.Apply(stats);
            Stats = stats;
        }
    }
}
