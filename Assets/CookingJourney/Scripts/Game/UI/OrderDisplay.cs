using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Keeps a ticket at the top and a bubble over the head for each waiting customer.</summary>
    public sealed class OrderDisplay
    {
        private readonly VisualElement tickets;
        private readonly VisualElement bubbles;
        private readonly CustomerLine line;
        private readonly FoodFactory food;
        private readonly Camera camera;
        private readonly Dictionary<CustomerOrder, (OrderCard ticket, OrderCard bubble)> cards =
            new Dictionary<CustomerOrder, (OrderCard, OrderCard)>();

        public OrderDisplay(VisualElement hud, CustomerLine line, FoodFactory food, Camera camera)
        {
            tickets = hud.Q("tickets");
            bubbles = hud.Q("bubbles");
            this.line = line;
            this.food = food;
            this.camera = camera;
        }

        public void Refresh()
        {
            CustomerAvatar[] waiting = line.Waiting.ToArray();
            foreach (CustomerOrder gone in cards.Keys.Except(waiting.Select(avatar => avatar.Order)).ToArray()) Remove(gone);
            foreach (CustomerAvatar avatar in waiting)
            {
                if (!cards.ContainsKey(avatar.Order)) Add(avatar.Order);
                (OrderCard ticket, OrderCard bubble) = cards[avatar.Order];
                ticket.Refresh();
                bubble.Refresh();
                Place(bubble, avatar.BubblePosition);
            }
        }

        private void Add(CustomerOrder order)
        {
            var ticket = new OrderCard(order, food.ColorOf);
            var bubble = new OrderCard(order, food.ColorOf);
            bubble.AddToClassList("order--bubble");
            tickets.Add(ticket);
            bubbles.Add(bubble);
            cards.Add(order, (ticket, bubble));
        }

        private void Remove(CustomerOrder order)
        {
            cards[order].ticket.RemoveFromHierarchy();
            cards[order].bubble.RemoveFromHierarchy();
            cards.Remove(order);
        }

        private void Place(VisualElement bubble, Vector3 position)
        {
            bool isInFront = camera.WorldToViewportPoint(position).z > 0;
            bubble.style.visibility = isInFront ? Visibility.Visible : Visibility.Hidden;
            if (!isInFront) return;
            Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(bubbles.panel, position, camera);
            bubble.style.left = point.x;
            bubble.style.top = point.y;
        }
    }
}
