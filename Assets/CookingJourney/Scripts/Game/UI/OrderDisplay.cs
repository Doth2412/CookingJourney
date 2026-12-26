using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>
    /// Tickets at the side for the most urgent orders, and a bubble over the heads of the closest customers.
    /// Orders that a machine already took are not shown, because the player has nothing to do for them.
    /// </summary>
    public sealed class OrderDisplay
    {
        private const int MaxTickets = 5;
        private const int MaxBubbles = 7;
        private const float NearDistance = 3.2f;
        private const float MinBubbleScale = 0.4f;

        private readonly VisualElement tickets;
        private readonly VisualElement bubbles;
        private readonly CustomerLine line;
        private readonly IconSet icons;
        private readonly Camera camera;
        private readonly Dictionary<CustomerOrder, OrderCard> ticketCards = new Dictionary<CustomerOrder, OrderCard>();
        private readonly Dictionary<CustomerOrder, OrderCard> bubbleCards = new Dictionary<CustomerOrder, OrderCard>();

        public OrderDisplay(VisualElement hud, CustomerLine line, IconSet icons, Camera camera)
        {
            tickets = hud.Q("tickets");
            bubbles = hud.Q("bubbles");
            this.line = line;
            this.icons = icons;
            this.camera = camera;
        }

        public void Refresh()
        {
            CustomerAvatar[] waiting = line.Waiting.Where(avatar => !avatar.Order.IsClaimedByMachine).ToArray();
            Sync(tickets, ticketCards, "order--ticket", waiting.Select(avatar => avatar.Order).OrderBy(order => order.PatienceLeft)
                .Take(MaxTickets).ToArray());

            Vector3 eye = camera.transform.position;
            CustomerAvatar[] closest = waiting.OrderBy(avatar => (avatar.BubblePosition - eye).sqrMagnitude).Take(MaxBubbles).ToArray();
            Sync(bubbles, bubbleCards, "order--bubble", closest.Select(avatar => avatar.Order).ToArray());
            foreach (CustomerAvatar avatar in closest) Place(bubbleCards[avatar.Order], avatar.BubblePosition);
        }

        private void Sync(VisualElement parent, Dictionary<CustomerOrder, OrderCard> cards, string shape, CustomerOrder[] orders)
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
                    card = new OrderCard(order, icons, shape);
                    cards.Add(order, card);
                    parent.Add(card);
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
