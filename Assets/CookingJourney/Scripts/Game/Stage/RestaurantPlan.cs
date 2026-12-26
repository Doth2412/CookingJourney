using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The prefabs of every act, in order. A new act is a new entry.</summary>
    public sealed class RestaurantPlan : ScriptableObject
    {
        [Serializable]
        public struct ActEntry
        {
            [Tooltip("The building. The next act tears it down.")]
            public ActRoom room;

            [Tooltip("What this act adds to the kitchen for good.")]
            public RestaurantPart additions;
        }

        [SerializeField] private ActEntry[] acts;

        public ActEntry this[int act] => acts[act];
    }
}
