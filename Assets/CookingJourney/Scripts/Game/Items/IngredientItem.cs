using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>One ingredient, raw or cooked.</summary>
    public sealed class IngredientItem : CarriedItem
    {
        private const float ColorBlendSpeed = 5f;
        private const float FlipSeconds = 0.3f;
        private const float FlipHeight = 0.25f;

        private Renderer topSide;
        private Renderer bottomSide;
        private Transform model;
        private Color rawColor;
        private float flipTimeLeft;

        public Ingredient Ingredient { get; private set; }
        public CookingProcess Cooking { get; private set; }
        public float Height { get; private set; }

        public FoodPortion Portion => new FoodPortion(Ingredient.Id, Cooking?.Grade ?? FoodGrade.Perfect);
        public bool IsUntouched => Cooking == null || (Cooking.HeatedSeconds <= 0 && Cooking.VisibleSide == Doneness.Raw);
        public override string DisplayName => Ingredient.Name;
        public override bool IsServable => Cooking != null && !Cooking.CanFlip;
        public override Dish AsDish() => new Dish(new[] { Portion });

        public void Initialize(Ingredient ingredient, Transform foodModel, Renderer top, Renderer bottom, Color color, float height)
        {
            Ingredient = ingredient;
            Cooking = ingredient.StartCooking();
            model = foodModel;
            topSide = top;
            bottomSide = bottom;
            rawColor = color;
            Height = height;
        }

        public void PlayFlip() => flipTimeLeft = FlipSeconds;

        protected override void Update()
        {
            base.Update();
            if (Cooking == null) return;
            ShowDoneness(topSide, Cooking.VisibleSide);
            ShowDoneness(bottomSide, Cooking.HeatedSide);
            AnimateFlip();
        }

        private void ShowDoneness(Renderer side, Doneness doneness)
        {
            Color target = DonenessColors.Get(doneness, rawColor);
            side.material.color = Color.Lerp(side.material.color, target, ColorBlendSpeed * Time.deltaTime);
        }

        private void AnimateFlip()
        {
            flipTimeLeft = Mathf.Max(0, flipTimeLeft - Time.deltaTime);
            float progress = 1 - flipTimeLeft / FlipSeconds;
            model.localPosition = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * FlipHeight);
            model.localRotation = Quaternion.Euler(progress * 360f, 0, 0);
        }
    }

    public static class DonenessColors
    {
        public static Color Get(Doneness doneness, Color raw)
        {
            switch (doneness)
            {
                case Doneness.Okay: return new Color(0.62f, 0.38f, 0.25f);
                case Doneness.Perfect: return new Color(0.78f, 0.45f, 0.12f);
                case Doneness.Overdone: return new Color(0.27f, 0.15f, 0.08f);
                case Doneness.Burnt: return new Color(0.04f, 0.04f, 0.04f);
                default: return raw;
            }
        }
    }
}
