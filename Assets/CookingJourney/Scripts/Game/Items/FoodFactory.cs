using System.Collections.Generic;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Builds food objects from primitive shapes. Real models will only change this class.</summary>
    public sealed class FoodFactory
    {
        private readonly FoodLook look;

        public FoodFactory(FoodLook look) => this.look = look;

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
            item.Initialize(ingredient, model, top, bottom, entry.color, entry.size.y);
            return item;
        }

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

        private Renderer CreateHalf(FoodLook.Entry entry, Transform parent, float centerHeight)
        {
            GameObject part = GameObject.CreatePrimitive(entry.shape);
            Object.Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(parent, false);
            part.transform.localPosition = Vector3.up * centerHeight;
            float meshHeight = entry.shape == PrimitiveType.Cylinder ? 2 : 1;
            part.transform.localScale = new Vector3(entry.size.x, entry.size.y / 2 / meshHeight, entry.size.z);
            var renderer = part.GetComponent<Renderer>();
            renderer.sharedMaterial = look.Material;
            renderer.material.color = entry.color;
            return renderer;
        }
    }
}
