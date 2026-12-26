using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>What a tool may use while it is held.</summary>
    public sealed class ToolContext
    {
        public GameServices Services { get; }
        public PlayerHand Hand { get; }
        public Transform Eye { get; }
        public FoodThrower Thrower { get; }

        /// <summary>What the player looks at within arm's reach, or null.</summary>
        public Interactable Target { get; set; }

        public GameSession Session => Services.Session;
        public RestaurantStats Stats => Session.Shop.Stats;

        public ToolContext(GameServices services, PlayerHand hand, Transform eye)
        {
            Services = services;
            Hand = hand;
            Eye = eye;
            Thrower = new FoodThrower(services, eye);
        }
    }

    /// <summary>One way of using the mouse buttons. A new verb is a new subclass.</summary>
    public abstract class Tool
    {
        protected ToolContext Context { get; }

        protected Tool(ToolContext context) => Context = context;

        public abstract ToolKind Kind { get; }
        public abstract string Name { get; }

        /// <summary>What the buttons would do now, or null.</summary>
        public abstract string GetPrompt();

        /// <summary>The left button was pressed in this frame.</summary>
        public virtual void Press() { }

        /// <summary>Called every frame while the left button is down.</summary>
        public virtual void Hold(float deltaSeconds) { }

        /// <summary>The right button was pressed in this frame.</summary>
        public virtual void PressSpecial() { }
    }
}
