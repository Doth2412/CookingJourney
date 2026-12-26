using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Where burgers are stacked.</summary>
    public sealed class AssemblyBoard : Interactable
    {
        [SerializeField] private Transform stackBase;

        private readonly BurgerAssembly burger = new BurgerAssembly();
        private readonly List<IngredientItem> layers = new List<IngredientItem>();

        public override string GetPrompt(PlayerHand hand)
        {
            if (!IsKitchenOpen) return null;
            if (hand.IsEmpty) return GetTakePrompt();
            if (!(hand.Held is IngredientItem item)) return null;
            if (burger.CanAdd(item.Portion))
                return !burger.IsEmpty && item.Ingredient.Id == BurgerAssembly.BunId ? "Đậy nắp" : $"Xếp {item.DisplayName}";
            return null;
        }

        public override void Interact(PlayerHand hand)
        {
            if (!hand.IsEmpty) Stack((IngredientItem)hand.Release());
            else if (burger.IsClosed) hand.Take(FinishBurger());
            else hand.Take(RemoveTop());
        }

        public override void ResetForNewDay()
        {
            foreach (IngredientItem layer in layers) Destroy(layer.gameObject);
            Clear();
        }

        private string GetTakePrompt()
        {
            if (burger.IsClosed) return "Lấy burger";
            return burger.IsEmpty ? null : $"Lấy lại {layers.Last().DisplayName}";
        }

        private void Stack(IngredientItem item)
        {
            burger.TryAdd(item.Portion);
            item.MoveTo(stackBase, Vector3.up * layers.Sum(layer => layer.Height));
            layers.Add(item);
            Services.Audio.Play(Sound.Place, transform.position);
        }

        private IngredientItem RemoveTop()
        {
            IngredientItem top = layers.Last();
            burger.TryRemoveTop();
            layers.Remove(top);
            Services.Audio.Play(Sound.Pick, transform.position);
            return top;
        }

        private DishItem FinishBurger()
        {
            DishItem dish = Services.Food.CreateDish(burger.ToDish(), layers, stackBase.position);
            Clear();
            Services.Audio.Play(Sound.Pick, transform.position);
            return dish;
        }

        private void Clear()
        {
            burger.Clear();
            layers.Clear();
        }
    }
}
