using System;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Shows an order as a stack of coloured layers with the patience left.</summary>
    public sealed class OrderCard : VisualElement
    {
        private readonly CustomerOrder order;
        private readonly VisualElement fill = new VisualElement();

        public OrderCard(CustomerOrder order, Func<string, Color> colorOf)
        {
            this.order = order;
            pickingMode = PickingMode.Ignore;
            AddToClassList("order");
            foreach (string id in order.Recipe.IngredientIds.Reverse())
            {
                var layer = new VisualElement();
                layer.AddToClassList("layer");
                layer.style.backgroundColor = colorOf(id);
                Add(layer);
            }
            Add(new Label(order.Recipe.Name));

            var bar = new VisualElement();
            bar.AddToClassList("patience");
            fill.AddToClassList("patience__fill");
            bar.Add(fill);
            Add(bar);
        }

        public void Refresh()
        {
            fill.style.width = Length.Percent(order.PatienceLeft * 100);
            EnableInClassList("order--worried", order.PatienceLeft < 0.5f);
            EnableInClassList("order--angry", order.PatienceLeft < 0.25f);
        }
    }
}
