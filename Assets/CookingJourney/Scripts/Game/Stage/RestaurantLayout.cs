using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Makes the building match the act and the upgrades that were bought.</summary>
    public sealed class RestaurantLayout : MonoBehaviour
    {
        [SerializeField] private StageObject[] objects;
        [Tooltip("Filled with slots in this order.")]
        [SerializeField] private CookingStation[] griddles;
        [SerializeField] private PlayerController player;
        [SerializeField] private CustomerLine customers;
        [SerializeField] private Camera playerCamera;
        [SerializeField] private Color[] skyColors;

        private GameSession session;

        /// <summary>The act on show. The epilogue goes back to the first one.</summary>
        public int Stage => session.Campaign.IsEpilogue ? 0 : session.Campaign.ActIndex;

        public void Construct(GameServices services)
        {
            session = services.Session;
            session.Shop.StatsChanged += Apply;
            session.Campaign.StageChanged += () =>
            {
                player.ReturnToStart();
                Demolish(services);
            };
            Apply();
        }

        private void Apply()
        {
            RestaurantStats stats = session.Shop.Stats;
            foreach (StageObject item in objects) item.target.SetActive(IsNeeded(item, stats));

            int slotsLeft = stats.GriddleSlots;
            foreach (CookingStation griddle in griddles)
            {
                griddle.SetSlotCount(slotsLeft);
                griddle.FlipWidth = stats.FlipWidth;
                slotsLeft -= griddle.SlotCount;
            }
            player.WalkSpeed = stats.WalkSpeed;
            customers.Stage = Stage;
            playerCamera.backgroundColor = skyColors[Stage];
        }

        private bool IsNeeded(StageObject item, RestaurantStats stats) =>
            Stage >= item.firstStage && Stage <= item.lastStage
            && (string.IsNullOrEmpty(item.recipeId) || stats.UnlockedRecipes.Contains(item.recipeId))
            && (string.IsNullOrEmpty(item.upgradeId) || (session.Shop.IsOwned(item.upgradeId) && !session.Campaign.IsEpilogue))
            && stats.Spots >= item.minSpots;

        /// <summary>The old walls burst in front of the player.</summary>
        private static void Demolish(GameServices services)
        {
            var brick = new Color(0.85f, 0.47f, 0.35f);
            for (int i = 0; i < 14; i++)
                services.Juice.Burst(new Vector3(Random.Range(-3.5f, 3.5f), Random.Range(0.5f, 2.5f), Random.Range(1.5f, 4f)), brick, 22);
            services.Juice.Shake(1);
            services.Audio.Play(Sound.Demolish, Vector3.up);
        }
    }
}
