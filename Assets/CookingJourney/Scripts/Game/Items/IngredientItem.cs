using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>One ingredient, raw or cooked.</summary>
    public sealed class IngredientItem : CarriedItem
    {
        private const float FlipSeconds = 0.3f;
        private const float FlipHeight = 0.25f;

        private FoodModel model;
        private Color color;
        private float flipTimeLeft;
        private bool isDish;
        private bool isSeasoned;

        public Ingredient Ingredient { get; private set; }
        public CookingProcess Cooking { get; private set; }
        public float Height => model.Height;

        public FoodPortion Portion => new FoodPortion(Ingredient.Id, isSeasoned ? FoodGrade.Perfect : Cooking?.Grade ?? FoodGrade.Perfect);
        public bool NeedsShaking => Ingredient.IsShaken && !Cooking.IsReady;
        public bool IsUntouched => Cooking == null || (Cooking.HeatedSeconds <= 0 && Cooking.VisibleSide == Doneness.Raw);
        public override string DisplayName => Ingredient.Name;
        public override bool IsServable => isDish && Cooking.IsReady;
        public override Color Color => color;
        public override Dish AsDish() => new Dish(new[] { Portion });
        public override void Season() => isSeasoned = true;

        public void Initialize(Ingredient ingredient, FoodModel foodModel, Color splatColor, bool isWholeDish)
        {
            Ingredient = ingredient;
            Cooking = ingredient.StartCooking();
            model = foodModel;
            color = splatColor;
            isDish = isWholeDish;
            ShowFill();
        }

        public void PlayFlip() => flipTimeLeft = FlipSeconds;
        public void ShowAsLayer(bool isFirst) => model.ShowAsLayer(isFirst);
        public void ShowWhole() => model.ShowWhole();

        protected override void Update()
        {
            base.Update();
            if (Cooking == null) return;
            model.BlendTowards(Cooking.VisibleSide, Cooking.HeatedSide, Time.deltaTime);
            ShowFill();
            AnimateFlip();
        }

        private void ShowFill()
        {
            if (Cooking != null) model.SetFill(Cooking.HeatedSeconds / Ingredient.Curve.PerfectAt);
        }

        private void AnimateFlip()
        {
            flipTimeLeft = Mathf.Max(0, flipTimeLeft - Time.deltaTime);
            float progress = 1 - flipTimeLeft / FlipSeconds;
            model.Root.localPosition = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * FlipHeight);
            model.Root.localRotation = Quaternion.Euler(progress * 360f, 0, 0);
        }
    }
}
