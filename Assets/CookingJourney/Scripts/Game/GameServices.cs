using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>What scene objects may use. Handed over once by <see cref="GameRoot"/>.</summary>
    public sealed class GameServices
    {
        public GameSession Session { get; }
        public FoodFactory Food { get; }
        public KitchenAudio Audio { get; }

        public GameServices(GameSession session, FoodFactory food, KitchenAudio audio)
        {
            Session = session;
            Food = food;
            Audio = audio;
        }
    }
}
