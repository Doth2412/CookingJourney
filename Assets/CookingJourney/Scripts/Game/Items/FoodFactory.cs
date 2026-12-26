using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CookingJourney.Game
{
    /// <summary>Builds food objects from primitive shapes. Real models will only change this class.</summary>
    public sealed class FoodFactory
    {
        private readonly FoodLook look;
        private readonly Func<string, Ingredient> findIngredient;
        private readonly HashSet<string> wholeDishes;

        public FoodFactory(FoodLook look, GameContent content)
        {
            this.look = look;
            Dictionary<string, Ingredient> ingredients = content.Ingredients.ToDictionary(ingredient => ingredient.Id);
            findIngredient = id => ingredients[id];
            wholeDishes = new HashSet<string>(content.Recipes.Where(recipe => recipe.IngredientIds.Count == 1).Select(recipe => recipe.IngredientIds[0]));
        }

        public Color ColorOf(string ingredientId) => look.Find(ingredientId).color;

        public IngredientItem CreateIngredient(Ingredient ingredient, Vector3 position)
        {
            FoodLook.Entry entry = look.Find(ingredient.Id);
            var root = new GameObject(ingredient.Name);
            root.transform.position = position;
            var model = new GameObject("Model").transform;
            model.SetParent(root.transform, false);

            // Two halves, so that each side can show its own doneness.
            float half = entry.size.y / 2;
            Renderer bottom = CreateHalf(entry, model, half / 2);
            Renderer top = CreateHalf(entry, model, half * 1.5f);

            var item = root.AddComponent<IngredientItem>();
            item.Initialize(ingredient, model, top, bottom, entry.color, entry.size.y, wholeDishes.Contains(ingredient.Id));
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

        /// <summary>Only the look of a dish, without any behaviour.</summary>
        public Transform CreateModel(IEnumerable<string> ingredientIds)
        {
            Transform model = new GameObject("Dish model").transform;
            float height = 0;
            foreach (string id in ingredientIds)
            {
                FoodLook.Entry entry = look.Find(id);
                Color color = findIngredient(id).NeedsCooking && entry.shape != PrimitiveType.Cube
                    ? Color.Lerp(entry.color, DonenessColors.Get(Doneness.Perfect, entry.color), 0.8f)
                    : entry.color;
                Transform layer = CreateShape(entry, model, new Vector3(entry.size.x, entry.size.y, entry.size.z), color).transform;
                layer.localPosition = Vector3.up * (height + entry.size.y / 2);
                height += entry.size.y;
            }
            return model;
        }

        private Renderer CreateHalf(FoodLook.Entry entry, Transform parent, float centerHeight)
        {
            Renderer half = CreateShape(entry, parent, new Vector3(entry.size.x, entry.size.y / 2, entry.size.z), entry.color);
            half.transform.localPosition = Vector3.up * centerHeight;
            return half;
        }

        private Renderer CreateShape(FoodLook.Entry entry, Transform parent, Vector3 size, Color color)
        {
            GameObject part = GameObject.CreatePrimitive(entry.shape);
            Object.Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            float meshHeight = entry.shape == PrimitiveType.Cylinder ? 2 : 1;
            part.transform.localScale = new Vector3(size.x, size.y / meshHeight, size.z);
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = look.Material;
            renderer.material.color = color;
            return renderer;
        }
    }
}
