using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The model of one kind of customer.</summary>
    [Serializable]
    public struct CustomerLook
    {
        public string customerId;
        public GameObject model;

        [Tooltip("Where the order bubble floats, above the tallest hat.")]
        public float bubbleHeight;
    }
}
