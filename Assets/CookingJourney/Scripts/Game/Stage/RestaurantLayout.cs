using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Puts the restaurant together from the prefabs of the plan: the room of this act, and the additions of every act so far.</summary>
    public sealed class RestaurantLayout : MonoBehaviour
    {
        [SerializeField] private RestaurantPlan plan;
        [SerializeField] private PlayerController player;
        [SerializeField] private StageLighting lighting;

        private readonly List<RestaurantPart> additions = new List<RestaurantPart>();
        private GameServices services;
        private int shownStage = -1;

        /// <summary>The act on show. The epilogue goes back to the first one.</summary>
        public int Stage => Session.Campaign.IsEpilogue ? 0 : Session.Campaign.ActIndex;

        public ActRoom Room { get; private set; }
        public IEnumerable<MachineStation> Machines => additions.SelectMany(part => part.Machines);

        /// <summary>Where the customer with this number waits.</summary>
        public Transform SpotOf(int number) => additions.SelectMany(part => part.Spots).ElementAt(number);

        /// <summary>The computer came with the first kitchen, which never goes away.</summary>
        public ManagementComputer Computer => additions[0].GetComponentInChildren<ManagementComputer>(true);

        private GameSession Session => services.Session;

        public void Construct(GameServices gameServices)
        {
            services = gameServices;
            Session.Shop.StatsChanged += Apply;
            Session.Campaign.StageChanged += () =>
            {
                player.ReturnToStart();
                Apply();
                Demolish();
            };
            Apply();
        }

        private void Apply()
        {
            if (shownStage != Stage) Rebuild();
            RestaurantStats stats = Session.Shop.Stats;
            Room.Part.Apply(Session);
            foreach (RestaurantPart part in additions) part.Apply(Session);

            int slotsLeft = stats.GriddleSlots;
            foreach (CookingStation griddle in additions.SelectMany(part => part.Griddles))
            {
                griddle.SetSlotCount(slotsLeft);
                griddle.FlipWidth = stats.FlipWidth;
                slotsLeft -= griddle.SlotCount;
            }
            player.WalkSpeed = stats.WalkSpeed;
        }

        private void Rebuild()
        {
            shownStage = Stage;
            if (Room != null) Remove(Room.gameObject);
            Room = Add(plan[Stage].room);
            Room.Part.Construct(services);
            lighting.Show(Room.Light);

            while (additions.Count > Stage + 1)
            {
                Remove(additions[additions.Count - 1].gameObject);
                additions.RemoveAt(additions.Count - 1);
            }
            while (additions.Count <= Stage)
            {
                RestaurantPart part = Add(plan[additions.Count].additions);
                part.Construct(services);
                additions.Add(part);
            }
        }

        private T Add<T>(T prefab) where T : Component
        {
            T part = Instantiate(prefab, transform);
            part.name = prefab.name;
            return part;
        }

        /// <summary>Destroying waits for the end of the frame, but nobody may find the old part until then.</summary>
        private static void Remove(GameObject part)
        {
            part.SetActive(false);
            Destroy(part);
        }

        /// <summary>The old walls burst in front of the player.</summary>
        private void Demolish()
        {
            var brick = new Color(0.85f, 0.47f, 0.35f);
            for (int i = 0; i < 14; i++)
                services.Juice.Burst(new Vector3(Random.Range(-3.5f, 3.5f), Random.Range(0.5f, 2.5f), Random.Range(1.5f, 4f)), brick, 22);
            services.Juice.Shake(1);
            services.Audio.Play(Sound.Demolish, Vector3.up);
        }
    }
}
