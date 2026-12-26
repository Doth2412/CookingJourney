using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Stacks a burger: a bun, then fillings, then a bun that closes it.</summary>
    public sealed class BurgerAssembly
    {
        public const string BunId = "bun";
        public const int MaxFillings = 8;

        private readonly List<FoodPortion> layers = new List<FoodPortion>();

        public IReadOnlyList<FoodPortion> Layers => layers;
        public bool IsEmpty => layers.Count == 0;
        public bool IsClosed => layers.Count > 1 && layers.Last().IngredientId == BunId;

        public bool CanAdd(FoodPortion portion)
        {
            if (IsClosed || portion.Grade == FoodGrade.Rejected) return false;
            bool isBun = portion.IngredientId == BunId;
            if (IsEmpty) return isBun;
            return isBun ? layers.Count > 1 : layers.Count <= MaxFillings;
        }

        public bool TryAdd(FoodPortion portion)
        {
            if (!CanAdd(portion)) return false;
            layers.Add(portion);
            return true;
        }

        public bool TryRemoveTop()
        {
            if (IsEmpty || IsClosed) return false;
            layers.RemoveAt(layers.Count - 1);
            return true;
        }

        public Dish ToDish() => new Dish(layers);

        public void Clear() => layers.Clear();
    }
}
