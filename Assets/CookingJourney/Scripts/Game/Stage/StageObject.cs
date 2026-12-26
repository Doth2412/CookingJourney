using System;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>An object of a part that exists only while some conditions hold. Empty fields do not matter.</summary>
    [Serializable]
    public struct StageObject
    {
        public GameObject target;
        public string recipeId;
        public string upgradeId;

        [Tooltip("The number of customer spots from which this is needed.")]
        public int minSpots;

        /// <summary>The epilogue forgets the upgrades, so nothing that was bought is shown in it.</summary>
        public void Apply(GameSession session)
        {
            RestaurantStats stats = session.Shop.Stats;
            target.SetActive((string.IsNullOrEmpty(recipeId) || stats.UnlockedRecipes.Contains(recipeId))
                && (string.IsNullOrEmpty(upgradeId) || (session.Shop.IsOwned(upgradeId) && !session.Campaign.IsEpilogue))
                && stats.Spots >= minSpots);
        }
    }
}
