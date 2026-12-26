using System.Collections.Generic;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The root of a prefab that the restaurant is put together from. It lists what others need to find inside.</summary>
    public sealed class RestaurantPart : MonoBehaviour
    {
        [Tooltip("Children that only show with a dish, an upgrade or enough customers.")]
        [SerializeField] private StageObject[] conditions;
        [SerializeField] private CookingStation[] griddles;
        [SerializeField] private MachineStation[] machines;
        [Tooltip("Where customers wait. They are filled in this order.")]
        [SerializeField] private Transform[] spots;

        public IReadOnlyList<CookingStation> Griddles => griddles;
        public IReadOnlyList<MachineStation> Machines => machines;
        public IReadOnlyList<Transform> Spots => spots;

        public void Construct(GameServices services)
        {
            foreach (Interactable interactable in GetComponentsInChildren<Interactable>(true)) interactable.Construct(services);
            foreach (CodeBoard board in GetComponentsInChildren<CodeBoard>(true)) board.Construct(services.Session);
        }

        public void Apply(GameSession session)
        {
            foreach (StageObject item in conditions) item.Apply(session);
        }
    }
}
