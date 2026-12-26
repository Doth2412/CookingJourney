using System;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>How each ingredient looks as a grey-box shape and as an icon colour.</summary>
    [CreateAssetMenu(menuName = "Cooking Journey/Food Look")]
    public sealed class FoodLook : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public string ingredientId;
            public PrimitiveType shape;
            public Vector3 size;
            public Color color;
        }

        [SerializeField] private Material material;
        [SerializeField] private Entry[] entries;

        public Material Material => material;
        public Entry Find(string ingredientId) => entries.First(entry => entry.ingredientId == ingredientId);
    }
}
