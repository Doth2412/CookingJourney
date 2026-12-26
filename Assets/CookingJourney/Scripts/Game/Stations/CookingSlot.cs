using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>One place that cooks one item.</summary>
    public sealed class CookingSlot : Interactable, IFoodSource
    {
        [SerializeField] private string[] acceptedIngredientIds;
        [Tooltip("The slot takes its own ingredient from the pantry, like a drink machine.")]
        [SerializeField] private bool feedsItself;
        [SerializeField] private ParticleSystem smoke;
        [SerializeField] private AudioSource sizzle;

        private CookingStation station;
        private Doneness lastDoneness;
        private IngredientItem reserved;

        public IngredientItem Item { get; private set; }

        /// <summary>True when nothing cooks here and nothing is on its way.</summary>
        public bool IsFree => IsKitchenOpen && Item == null && reserved == null;
        public bool WantsFlip => Item != null && Item.Cooking.CanFlip && !Item.Cooking.IsReady && Item.Cooking.HeatedSide != Doneness.Raw;
        public bool HasFood => Item != null && Item.Cooking.Grade == FoodGrade.Perfect;

        private string OwnIngredientId => acceptedIngredientIds[0];

        public void AssignTo(CookingStation owner) => station = owner;

        public override string GetPrompt(PlayerHand hand)
        {
            if (!IsKitchenOpen) return null;
            if (Item == null)
            {
                if (Accepts(hand.Held)) return $"Đặt {hand.Held.DisplayName}";
                return feedsItself && !hand.IsFull ? $"Rót {Session.Pantry.Find(OwnIngredientId).Name}" : null;
            }

            string state = Describe(Item.Cooking.HeatedSide);
            if (Item.Cooking.IsReady) return !hand.IsFull ? $"Lấy {Item.DisplayName} ({state})" : null;
            return Item.Cooking.CanFlip ? $"Lật {Item.DisplayName} ({state})" : null;
        }

        public override void Interact(PlayerHand hand)
        {
            if (Item == null)
            {
                Place(Accepts(hand.Held) ? (IngredientItem)hand.Release() : CreateOwnItem());
                return;
            }

            if (Item.Cooking.IsReady) hand.Take(RemoveItem());
            else station.FlipFrom(this);
        }

        public void Flip()
        {
            Item.Cooking.Flip();
            Item.PlayFlip();
            lastDoneness = Item.Cooking.HeatedSide;
            Services.Audio.Play(Sound.Flip, transform.position);
        }

        public bool Accepts(string ingredientId) => acceptedIngredientIds.Contains(ingredientId);

        /// <summary>Keeps the slot for food that is still in the air.</summary>
        public void Reserve(IngredientItem item) => reserved = item;

        public void FlipFromAfar() => station.FlipFrom(this);

        public CarriedItem TakeFood() => RemoveItem();

        public override bool CanReceive(CarriedItem item) =>
            IsKitchenOpen && Item == null && Accepts(item) && (reserved == null || reserved == item);

        public override void Receive(CarriedItem item) => Place((IngredientItem)item);

        public override void ResetForNewDay()
        {
            if (Item != null) Destroy(RemoveItem().gameObject);
        }

        private void Update()
        {
            if (Item == null) return;
            Item.Cooking.Advance(Time.deltaTime * Session.Shop.Stats.CookSpeed, Session.Shop.Stats.NeverBurns);
            Doneness doneness = Item.Cooking.HeatedSide;
            if (doneness == Doneness.Perfect && lastDoneness != Doneness.Perfect)
                Services.Audio.Play(Sound.Perfect, transform.position);
            lastDoneness = doneness;
            ShowHeat(doneness);
        }

        private bool Accepts(CarriedItem item) =>
            item is IngredientItem food && Accepts(food.Ingredient.Id) && !food.Cooking.IsReady;

        private IngredientItem CreateOwnItem()
        {
            Ingredient ingredient = Session.Pantry.Take(OwnIngredientId, Session.Day.Forecast.IngredientCostFactor);
            return Services.Food.CreateIngredient(ingredient, transform.position);
        }

        private void Place(IngredientItem item)
        {
            Item = item;
            reserved = null;
            item.MoveTo(transform, Vector3.zero);
            lastDoneness = item.Cooking.HeatedSide;
            // Two slots at the same point of the recording would sound like one.
            sizzle.time = Random.value * sizzle.clip.length;
            sizzle.Play();
            Services.Audio.Play(Sound.Place, transform.position);
        }

        private IngredientItem RemoveItem()
        {
            IngredientItem item = Item;
            Item = null;
            sizzle.Stop();
            SetSmoke(0, Color.clear);
            Services.Audio.Play(Sound.Pick, transform.position);
            return item;
        }

        private void ShowHeat(Doneness doneness)
        {
            sizzle.pitch = 0.9f + 0.07f * (int)doneness;
            sizzle.volume = 0.3f + 0.1f * (int)doneness;
            if (doneness == Doneness.Burnt) SetSmoke(9, new Color(0.1f, 0.1f, 0.1f, 0.7f));
            else if (doneness == Doneness.Overdone) SetSmoke(4, new Color(0.5f, 0.5f, 0.5f, 0.5f));
            else SetSmoke(0, Color.clear);
        }

        private void SetSmoke(float rate, Color color)
        {
            smoke.SetRate(rate);
            ParticleSystem.MainModule main = smoke.main;
            if (rate > 0) main.startColor = color;
        }

        private static string Describe(Doneness doneness)
        {
            switch (doneness)
            {
                case Doneness.Raw: return "chưa tới";
                case Doneness.Okay: return "được";
                case Doneness.Perfect: return "hoàn hảo!";
                case Doneness.Overdone: return "quá tay";
                default: return "hỏng rồi";
            }
        }
    }
}
