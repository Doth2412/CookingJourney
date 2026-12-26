using System;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Makes the room match the upgrades that were bought.</summary>
    public sealed class RestaurantLayout : MonoBehaviour
    {
        [Serializable]
        private struct Unlockable
        {
            public string recipeId;
            public GameObject target;
        }

        [Serializable]
        private struct UpgradeProp
        {
            public string upgradeId;
            public GameObject target;
        }

        [SerializeField] private Unlockable[] unlockables;
        [SerializeField] private UpgradeProp[] props;
        [SerializeField] private CookingStation griddle;
        [SerializeField] private PlayerController player;

        private UpgradeShop shop;

        public void Construct(UpgradeShop upgradeShop)
        {
            shop = upgradeShop;
            shop.StatsChanged += Apply;
            Apply();
        }

        private void Apply()
        {
            RestaurantStats stats = shop.Stats;
            foreach (Unlockable item in unlockables) item.target.SetActive(stats.UnlockedRecipes.Contains(item.recipeId));
            foreach (UpgradeProp prop in props) prop.target.SetActive(shop.IsOwned(prop.upgradeId));
            griddle.SetSlotCount(stats.GriddleSlots);
            griddle.FlipWidth = stats.FlipWidth;
            player.WalkSpeed = stats.WalkSpeed;
        }
    }
}
