using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A part of the scene that exists only while some conditions hold. Empty fields do not matter.</summary>
    [Serializable]
    public struct StageObject
    {
        public GameObject target;
        public int firstStage;
        public int lastStage;
        public string recipeId;
        public string upgradeId;

        [Tooltip("The number of customer spots from which this is needed.")]
        public int minSpots;
    }
}
