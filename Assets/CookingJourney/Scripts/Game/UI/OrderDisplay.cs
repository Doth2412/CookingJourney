using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Tickets at the side for the most urgent orders, and a bubble over the head of each customer in view.</summary>
    public sealed class OrderDisplay
    {
        private const int MaxTickets = 5;
        private const float NearDistance = 5f;
        private const float MinBubbleScale = 0.45f;

        private readonly VisualElement tickets;
        private readonly VisualElement bubbles;
        private readonly CustomerLine line;
        private readonly FoodFactory food;
        private readonly Camera camera;
        private readonly Dictionary<CustomerOrder, OrderCard> ticketCards = new Dictionary<CustomerOrder, OrderCard>();
        private readonly Dictionary<CustomerOrder, OrderCard> bubbleCards = new Dictionary<CustomerOrder, OrderCard>();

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
            Sync(tickets, ticketCards, waiting.Select(avatar => avatar.Order).Where(order => !order.IsClaimedByMachine)
                .OrderBy(order => order.PatienceLeft).Take(MaxTickets).ToArray());
            Sync(bubbles, bubbleCards, waiting.Select(avatar => avatar.Order).ToArray());
            foreach (CustomerAvatar avatar in waiting) Place(bubbleCards[avatar.Order], avatar.BubblePosition);
        }

        private void Sync(VisualElement parent, Dictionary<CustomerOrder, OrderCard> cards, CustomerOrder[] orders)
        {
            foreach (CustomerOrder gone in cards.Keys.Except(orders).ToArray())
            {
                cards[gone].RemoveFromHierarchy();
                cards.Remove(gone);
            }
            foreach (CustomerOrder order in orders)
            {
                if (!cards.TryGetValue(order, out OrderCard card))
                {
                    card = new OrderCard(order, food.ColorOf);
                    cards.Add(order, card);
                    parent.Add(card);
                    if (parent == bubbles) card.AddToClassList("order--bubble");
                }
                card.Refresh();
            }
        }

        private void Place(VisualElement bubble, Vector3 position)
        {
            float depth = camera.WorldToViewportPoint(position).z;
            bubble.style.visibility = depth > 0 ? Visibility.Visible : Visibility.Hidden;
            if (depth <= 0) return;
            Vector2 point = RuntimePanelUtils.CameraTransformWorldToPanel(bubbles.panel, position, camera);
            float scale = Mathf.Clamp(NearDistance / depth, MinBubbleScale, 1);
            bubble.style.scale = new Scale(new Vector3(scale, scale, 1));
            bubble.style.left = point.x;
            bubble.style.top = point.y;
        }
    }
}
