using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Gives one kind of ingredient from the pantry.</summary>
    public sealed class IngredientCrate : Interactable
    {
        [SerializeField] private string ingredientId;
        [SerializeField] private Transform spawnPoint;

        private float MarketFactor => (float)Session.Day.Forecast.IngredientCostFactor;

        public string IngredientId => ingredientId;

        public override string GetPrompt(PlayerHand hand)
        {
            if (!IsKitchenOpen) return null;
            string displayName = Session.Pantry.Find(ingredientId).Name;
            if (CanReturn(hand)) return $"Trả lại {displayName}";
            if (hand.IsFull) return null;
            int count = Session.Pantry.Count(ingredientId);
            return count > 0 ? $"Lấy {displayName} (còn {count})" : $"Hết {displayName}! Giao gấp, giá gấp 3";
        }

        public override void Interact(PlayerHand hand)
        {
            if (CanReturn(hand))
            {
                Session.Pantry.Return(ingredientId);
                Destroy(hand.Release().gameObject);
            }
            else
            {
                Ingredient ingredient = Session.Pantry.Take(ingredientId, MarketFactor);
                hand.Take(Services.Food.CreateIngredient(ingredient, spawnPoint.position));
            }
            Services.Audio.Play(Sound.Pick, transform.position);
        }

        /// <summary>With room left in the hand, a click takes more instead.</summary>
        private bool CanReturn(PlayerHand hand) => hand.IsFull &&
            hand.Held is IngredientItem item && item.Ingredient.Id == ingredientId && item.IsUntouched;
    }
}
