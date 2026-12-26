using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Holds one item, or several once there is a tray. The last one taken is used first.</summary>
    public sealed class PlayerHand : MonoBehaviour
    {
        private const float ItemSpacing = 0.19f;

        /// <summary>A full tray is wide, so it is held lower and further away.</summary>
        private static readonly Vector3 TrayOffset = new Vector3(0.02f, -0.12f, 0.12f);

        [SerializeField] private Transform anchor;
        [SerializeField] private GameObject palm;
        [SerializeField] private GameObject tray;

        private readonly List<CarriedItem> items = new List<CarriedItem>();

        public int Capacity { get; set; } = 1;

        public IReadOnlyList<CarriedItem> Items => items;
        public CarriedItem Held => items.LastOrDefault();
        public bool IsEmpty => items.Count == 0;
        public bool IsFull => items.Count >= Capacity;

        public void Take(CarriedItem item)
        {
            Debug.Assert(!IsFull, "The hand is full.");
            items.Add(item);
            Arrange();
        }

        public CarriedItem Release() => Release(Held);

        public CarriedItem Release(CarriedItem item)
        {
            items.Remove(item);
            Arrange();
            return item;
        }

        /// <summary>The held item that suits this order, or null.</summary>
        public CarriedItem FindFor(CustomerOrder order) =>
            items.LastOrDefault(item => item.IsServable && order.Judge(item.AsDish()) != FoodGrade.Rejected);

        /// <summary>Shaking the view shakes the drinks.</summary>
        public void Shake(float amount)
        {
            const float secondsPerDegree = 0.0016f;
            foreach (IngredientItem drink in items.OfType<IngredientItem>().Where(item => item.NeedsShaking))
                drink.Cooking.Advance(amount * secondsPerDegree);
        }

        public void Discard()
        {
            foreach (CarriedItem item in items) Destroy(item.gameObject);
            items.Clear();
            Arrange();
        }

        private void Arrange()
        {
            const int perRow = 4;
            bool needsTray = items.Count > 1;
            palm.SetActive(!needsTray);
            tray.SetActive(needsTray);
            Vector3 origin = needsTray ? TrayOffset : Vector3.zero;
            for (int i = 0; i < items.Count; i++)
            {
                var offset = new Vector3(-(i % perRow) * ItemSpacing, i / perRow * ItemSpacing * 0.9f, i / perRow * 0.1f);
                items[i].MoveTo(anchor, origin + offset);
            }
        }
    }
}
