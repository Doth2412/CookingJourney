using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Builds food objects from the models in <see cref="FoodLook"/>.</summary>
    public sealed class FoodFactory
    {
        private readonly FoodLook look;
        private readonly HashSet<string> wholeDishes;

        public FoodFactory(FoodLook look, GameContent content)
        {
            this.look = look;
            wholeDishes = new HashSet<string>(content.Recipes.Where(recipe => recipe.IngredientIds.Count == 1).Select(recipe => recipe.IngredientIds[0]));
        }

        public Color ColorOf(string ingredientId) => look.Find(ingredientId).color;

        public IngredientItem CreateIngredient(Ingredient ingredient, Vector3 position)
        {
            FoodLook.Entry entry = look.Find(ingredient.Id);
            var root = new GameObject(ingredient.Name);
            root.transform.position = position;
            var item = root.AddComponent<IngredientItem>();
            item.Initialize(ingredient, new FoodModel(entry, root.transform), entry.color, wholeDishes.Contains(ingredient.Id));
            return item;
        }

        /// <summary>Joins layers that were stacked by hand.</summary>
        public DishItem CreateDish(Dish dish, IEnumerable<IngredientItem> layers, Vector3 position)
        {
            var root = new GameObject("Burger");
            root.transform.position = position;
            float height = 0;
            foreach (IngredientItem layer in layers)
            {
                layer.MoveTo(root.transform, Vector3.up * height);
                height += layer.Height;
            }
            var item = root.AddComponent<DishItem>();
            item.Initialize(dish);
            return item;
        }

        /// <summary>Makes a dish that a machine put together.</summary>
        public DishItem CreateDish(Dish dish, Vector3 position)
        {
            DishItem item = CreateDish(dish, new IngredientItem[0], position);
            CreateModel(dish.Portions.Select(portion => portion.IngredientId)).SetParent(item.transform, false);
            return item;
        }

        /// <summary>Only the look of a finished dish, without any behaviour.</summary>
        public Transform CreateModel(IEnumerable<string> ingredientIds)
        {
            Transform root = new GameObject("Dish model").transform;
            float height = 0;
            foreach (string id in ingredientIds)
            {
                var layer = new FoodModel(look.Find(id), root);
                layer.ShowCooked();
                layer.ShowAsLayer(isFirst: height <= 0);
                layer.Root.localPosition = Vector3.up * height;
                height += layer.Height;
            }
            return root;
        }
    }
}
