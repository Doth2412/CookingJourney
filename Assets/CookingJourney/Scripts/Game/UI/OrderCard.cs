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
        private readonly VisualElement fill = new VisualElement();

        public CustomerOrder Order { get; }

        public OrderCard(CustomerOrder order, Func<string, Color> colorOf)
        {
            Order = order;
            pickingMode = PickingMode.Ignore;
            AddToClassList("order");
            if (order.Customer.AcceptsAnything) AddText("?", "Món nào cũng được");
            else if (order.Customer.OrdersByCode) AddText(CodeBoard.CodeOf(order.Recipe), "Tra bảng trên tường");
            else AddLayers(order.Recipe, colorOf);
            if (order.Customer.OnlyPerfect) Add(new Label("★ Chỉ nhận hoàn hảo"));
            AddPatience();
        }

        public void Refresh()
        {
            fill.style.width = Length.Percent(Order.PatienceLeft * 100);
            EnableInClassList("order--worried", Order.PatienceLeft < 0.5f);
            EnableInClassList("order--angry", Order.PatienceLeft < 0.25f);
            EnableInClassList("order--claimed", Order.IsClaimedByMachine);
        }

        private void AddText(string code, string hint)
        {
            var label = new Label(code);
            label.AddToClassList("order__code");
            Add(label);
            Add(new Label(hint));
        }

        private void AddLayers(Recipe recipe, Func<string, Color> colorOf)
        {
            foreach (string id in recipe.IngredientIds.Reverse())
            {
                var layer = new VisualElement();
                layer.AddToClassList("layer");
                layer.style.backgroundColor = colorOf(id);
                Add(layer);
            }
            Add(new Label(recipe.Name));
        }

        private void AddPatience()
        {
            var bar = new VisualElement();
            bar.AddToClassList("patience");
            fill.AddToClassList("patience__fill");
            bar.Add(fill);
            Add(bar);
        }
    }
}
