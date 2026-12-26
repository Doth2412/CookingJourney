using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Shows an order as a picture of its layers with the patience left.</summary>
    public sealed class OrderCard : VisualElement
    {
        private readonly VisualElement fill = new VisualElement { pickingMode = PickingMode.Ignore };

        public CustomerOrder Order { get; }

        /// <param name="shape">The class that makes it a ticket or a bubble.</param>
        public OrderCard(CustomerOrder order, IconSet icons, string shape)
        {
            Order = order;
            pickingMode = PickingMode.Ignore;
            AddToClassList("order");
            AddToClassList(shape);

            var text = new VisualElement { pickingMode = PickingMode.Ignore };
            text.AddToClassList("order__text");
            if (order.Customer.AcceptsAnything) AddCode("?", text, "Món nào cũng được");
            else if (order.Customer.OrdersByCode) AddCode(CodeBoard.CodeOf(order.Recipe), text, "Tra bảng trên tường");
            else
            {
                Add(IconSet.Picture(icons.Order(order.Recipe), "order__picture"));
                text.Add(UiKit.Text(order.Recipe.Name, "order__name"));
            }
            Add(text);
            text.Add(CreatePatience());
            if (order.Customer.OnlyPerfect) Add(IconSet.Picture(null, "order__star"));
        }

        public void Refresh()
        {
            fill.style.width = Length.Percent(Order.PatienceLeft * 100);
            EnableInClassList("order--worried", Order.PatienceLeft < 0.5f && Order.PatienceLeft >= 0.25f);
            EnableInClassList("order--angry", Order.PatienceLeft < 0.25f);
        }

        private void AddCode(string code, VisualElement text, string hint)
        {
            Add(UiKit.Text(code, "order__code"));
            text.Add(UiKit.Text(hint, "order__name"));
        }

        private VisualElement CreatePatience()
        {
            var bar = new VisualElement { pickingMode = PickingMode.Ignore };
            bar.AddToClassList("patience");
            fill.AddToClassList("patience__fill");
            bar.Add(fill);
            return bar;
        }
    }
}
