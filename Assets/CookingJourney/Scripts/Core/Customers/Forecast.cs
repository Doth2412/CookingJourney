namespace CookingJourney.Core
{
    /// <summary>Tomorrow's news and how it changes the shift.</summary>
    public sealed class Forecast
    {
        public string Id { get; }
        public string Headline { get; }
        public string Effect { get; }
        public double DemandFactor { get; }
        public float PatienceFactor { get; }
        public double IngredientCostFactor { get; }
        public double TipFactor { get; }
        public bool IgnoresHighPrices { get; }

        public Forecast(string id, string headline, string effect, double demandFactor = 1, float patienceFactor = 1,
            double ingredientCostFactor = 1, double tipFactor = 1, bool ignoresHighPrices = false)
        {
            Id = id;
            Headline = headline;
            Effect = effect;
            DemandFactor = demandFactor;
            PatienceFactor = patienceFactor;
            IngredientCostFactor = ingredientCostFactor;
            TipFactor = tipFactor;
            IgnoresHighPrices = ignoresHighPrices;
        }
    }
}
