using System.Collections.Generic;
using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>What scene objects may use. Handed over once by <see cref="GameRoot"/>.</summary>
    public sealed class GameServices
    {
        public GameSession Session { get; }
        public FoodFactory Food { get; }
        public KitchenAudio Audio { get; }
        public Juice Juice { get; }

        /// <summary>Everything that can be clicked, thrown at or shot at right now.</summary>
        public List<Interactable> Interactables { get; } = new List<Interactable>();

        public GameServices(GameSession session, FoodFactory food, KitchenAudio audio, Juice juice)
        {
            Session = session;
            Food = food;
            Audio = audio;
            Juice = juice;
        }
    }
}
