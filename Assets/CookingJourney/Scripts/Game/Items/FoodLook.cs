using System;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>How each ingredient looks in the world, and the colour it leaves when it splats.</summary>
    [CreateAssetMenu(menuName = "Cooking Journey/Food Look")]
    public sealed class FoodLook : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string ingredientId;
            public GameObject model;

            [Tooltip("How much higher the next layer of a burger sits.")]
            public float height;

            [Tooltip("Also the colour of raw food on the parts that show doneness.")]
            public Color color;
        }

        [SerializeField] private Entry[] entries;

        public Entry Find(string ingredientId) => entries.First(entry => entry.ingredientId == ingredientId);
    }
}
