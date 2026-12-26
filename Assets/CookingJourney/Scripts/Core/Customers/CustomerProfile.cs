namespace CookingJourney.Core
{
    /// <summary>A kind of customer and how they behave.</summary>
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

        public CustomerProfile(string id, string name, float patienceSeconds, double fastTipRate,
            double spawnWeight, string fixedRecipeId = null, double? fixedPrice = null)
        {
            Id = id;
            Name = name;
            PatienceSeconds = patienceSeconds;
            FastTipRate = fastTipRate;
            SpawnWeight = spawnWeight;
            FixedRecipeId = fixedRecipeId;
            FixedPrice = fixedPrice;
        }
    }
}
