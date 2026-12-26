using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Where burgers are stacked by hand. With the robot, one cooked patty becomes the burger someone wants.</summary>
    public sealed class AssemblyBoard : Interactable, IFoodSource
    {
        private const string Patty = "patty";

        [SerializeField] private Transform stackBase;

        private readonly BurgerAssembly burger = new BurgerAssembly();
        private readonly List<IngredientItem> layers = new List<IngredientItem>();
        private DishItem finished;

        public bool HasFood => finished != null;

        private bool IsEmpty => finished == null && burger.IsEmpty;

        public override string GetPrompt(PlayerHand hand)
        {
            if (!IsKitchenOpen) return null;
            if (hand.Held is IngredientItem item && CanReceive(item))
            {
                if (WantsRobot(item)) return "Để robot xếp";
                return !burger.IsEmpty && item.Ingredient.Id == BurgerAssembly.BunId ? "Đậy nắp" : $"Xếp {item.DisplayName}";
            }
            if (hand.IsFull || IsEmpty) return null;
            return finished != null ? $"Lấy {finished.DisplayName}" : $"Lấy lại {layers.Last().DisplayName}";
        }

        public override void Interact(PlayerHand hand)
        {
            if (!hand.IsEmpty && CanReceive(hand.Held)) Receive(hand.Release());
            else hand.Take(finished != null ? TakeFood() : RemoveTop());
        }

        public override bool CanReceive(CarriedItem item) => IsKitchenOpen && finished == null && item is IngredientItem food
            && (burger.CanAdd(food.Portion) || WantsRobot(food));

        public override void Receive(CarriedItem item)
        {
            var food = (IngredientItem)item;
            if (WantsRobot(food)) AssembleFor(FindBurgerOrder(), food);
            else Stack(food);
        }

        public CarriedItem TakeFood()
        {
            DishItem dish = finished;
            finished = null;
            Services.Audio.Play(Sound.Pick, transform.position);
            return dish;
        }

        public override void ResetForNewDay()
        {
            foreach (IngredientItem layer in layers) Destroy(layer.gameObject);
            if (finished != null) Destroy(finished.gameObject);
            finished = null;
            Clear();
        }

        private bool WantsRobot(IngredientItem item) => IsEmpty && Session.Shop.Stats.AssemblesBurgers
            && item.Ingredient.Id == Patty && item.Portion.Grade != FoodGrade.Rejected && FindBurgerOrder() != null;

        /// <summary>Prefers customers nobody cooks for, but the player may also beat a machine to it.</summary>
        private CustomerOrder FindBurgerOrder() => Session.Day.Phase != DayPhase.Service ? null : Session.Day.Shift.Orders
            .Where(order => !order.IsPlannedByPlayer && order.Recipe.IngredientIds.Contains(Patty))
            .OrderBy(order => order.IsClaimedByMachine).ThenBy(order => order.PatienceLeft).FirstOrDefault();

        private void AssembleFor(CustomerOrder order, IngredientItem patty)
        {
            order.IsPlannedByPlayer = true;
            bool isPattyUsed = false;
            foreach (string id in order.Recipe.IngredientIds)
            {
                if (id == Patty && !isPattyUsed) isPattyUsed = true;
                else Session.Pantry.Take(id, Session.Day.Forecast.IngredientCostFactor);
            }
            FoodGrade grade = patty.Portion.Grade;
            Destroy(patty.gameObject);
            Finish(Services.Food.CreateDish(Dish.Of(order.Recipe.IngredientIds, grade), stackBase.position));
            Services.Juice.Burst(stackBase.position, new Color(1, 0.85f, 0.4f), 8);
        }

        private void Stack(IngredientItem item)
        {
            burger.TryAdd(item.Portion);
            item.MoveTo(stackBase, Vector3.up * layers.Sum(layer => layer.Height));
            item.ShowAsLayer(isFirst: layers.Count == 0);
            layers.Add(item);
            Services.Audio.Play(Sound.Place, transform.position);
            if (!burger.IsClosed) return;
            DishItem dish = Services.Food.CreateDish(burger.ToDish(), layers, stackBase.position);
            Clear();
            Finish(dish);
        }

        private void Finish(DishItem dish)
        {
            finished = dish;
            dish.MoveTo(stackBase, Vector3.zero);
            Services.Audio.Play(Sound.Done, transform.position);
        }

        private IngredientItem RemoveTop()
        {
            IngredientItem top = layers.Last();
            burger.TryRemoveTop();
            layers.Remove(top);
            top.ShowWhole();
            Services.Audio.Play(Sound.Pick, transform.position);
            return top;
        }

        private void Clear()
        {
            burger.Clear();
            layers.Clear();
        }
    }
}
