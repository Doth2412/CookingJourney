using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Sells upgrades. Each branch is bought in order, and every act extends the branches.</summary>
    public sealed class UpgradeShop
    {
        private readonly Wallet wallet;
        private readonly GameContent content;
        private readonly Campaign campaign;
        private readonly HashSet<string> owned;

        public UpgradeShop(Wallet wallet, GameContent content, Campaign campaign, IEnumerable<string> owned)
        {
            this.wallet = wallet;
            this.content = content;
            this.campaign = campaign;
            this.owned = new HashSet<string>(owned);
            RebuildStats();
            campaign.StageChanged += Refresh;
        }

        public RestaurantStats Stats { get; private set; }
        public IEnumerable<string> OwnedIds => owned;

        /// <summary>Raised after a purchase or a change of act. <see cref="Stats"/> is new.</summary>
        public event Action StatsChanged;
        public event Action<Upgrade> Purchased;

        public bool IsOwned(Upgrade upgrade) => IsOwned(upgrade.Id);
        public bool IsOwned(string upgradeId) => owned.Contains(upgradeId);

        /// <summary>Upgrades of the acts reached so far. The endless ones have no list.</summary>
        public IEnumerable<Upgrade> InBranch(UpgradeBranch branch) =>
            campaign.ReachedActs.SelectMany(act => act.Upgrades).Where(upgrade => upgrade.Branch == branch);

        public Upgrade NextIn(UpgradeBranch branch) =>
            InBranch(branch).FirstOrDefault(upgrade => !IsOwned(upgrade))
            ?? (campaign.IsEndless ? EndlessUpgrades(branch).First(upgrade => !IsOwned(upgrade)) : null);

        public bool CanBuy(Upgrade upgrade) => upgrade.Id == NextIn(upgrade.Branch)?.Id && wallet.CanAfford(upgrade.Cost);

        public bool TryBuy(Upgrade upgrade)
        {
            if (!CanBuy(upgrade) || !wallet.TrySpend(upgrade.Cost)) return false;
            owned.Add(upgrade.Id);
            Refresh();
            Purchased?.Invoke(upgrade);
            return true;
        }

        private IEnumerable<Upgrade> EndlessUpgrades(UpgradeBranch branch)
        {
            for (int level = 1; ; level++) yield return content.Endless.UpgradeAt(branch, level);
        }

        private void Refresh()
        {
            RebuildStats();
            StatsChanged?.Invoke();
        }

        private void RebuildStats()
        {
            var stats = new RestaurantStats();
            stats.UnlockedRecipes.Add(content.StartingRecipeId);
            Stats = stats;
            if (campaign.IsEpilogue) return;

            foreach (Act act in campaign.ReachedActs)
            {
                foreach (Action<RestaurantStats> effect in act.Effects) effect(stats);
                foreach (Upgrade upgrade in act.Upgrades.Where(IsOwned)) upgrade.Apply(stats);
            }
            foreach (UpgradeBranch branch in Enum.GetValues(typeof(UpgradeBranch)))
                foreach (Upgrade upgrade in EndlessUpgrades(branch).TakeWhile(IsOwned)) upgrade.Apply(stats);
        }
    }
}
