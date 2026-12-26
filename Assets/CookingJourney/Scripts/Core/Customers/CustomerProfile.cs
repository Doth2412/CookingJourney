namespace CookingJourney.Core
{
    /// <summary>A kind of customer and how they behave. Every optional trait changes how the player has to play.</summary>
    public sealed class CustomerProfile
    {
        public string Id { get; }
        public string Name { get; }
        public float PatienceSeconds { get; }
        public double FastTipRate { get; }
        public double SpawnWeight { get; }

        /// <summary>Set when this customer always orders the same dish.</summary>
        public string FixedRecipeId { get; }

        /// <summary>Set when this customer always pays the same amount.</summary>
        public double? FixedPrice { get; }

        public double PriceFactor { get; }

        /// <summary>How many people come together and order the same dish.</summary>
        public int GroupSize { get; }

        /// <summary>Sends back anything that is not perfect.</summary>
        public bool OnlyPerfect { get; }

        /// <summary>Fans who block the way until they are chased off.</summary>
        public int Fans { get; }

        /// <summary>Orders with a code that has to be looked up on the wall.</summary>
        public bool OrdersByCode { get; }

        /// <summary>Hovers out of reach, so food has to fly.</summary>
        public bool Floats { get; }

        /// <summary>Whatever arrives is what they remember ordering.</summary>
        public bool AcceptsAnything { get; }

        public CustomerProfile(string id, string name, float patienceSeconds, double fastTipRate, double spawnWeight,
            string fixedRecipeId = null, double? fixedPrice = null, double priceFactor = 1, int groupSize = 1,
            bool onlyPerfect = false, int fans = 0, bool ordersByCode = false, bool floats = false, bool acceptsAnything = false)
        {
            Id = id;
            Name = name;
            PatienceSeconds = patienceSeconds;
            FastTipRate = fastTipRate;
            SpawnWeight = spawnWeight;
            FixedRecipeId = fixedRecipeId;
            FixedPrice = fixedPrice;
            PriceFactor = priceFactor;
            GroupSize = groupSize;
            OnlyPerfect = onlyPerfect;
            Fans = fans;
            OrdersByCode = ordersByCode;
            Floats = floats;
            AcceptsAnything = acceptsAnything;
        }
    }
}
