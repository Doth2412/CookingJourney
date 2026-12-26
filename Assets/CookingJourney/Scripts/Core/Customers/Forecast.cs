using System;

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

        /// <summary>Seconds in the middle of the shift during which machines stand still.</summary>
        public float OutageSeconds { get; }

        /// <summary>How much more or less than usual people order a dish.</summary>
        public Func<Recipe, double> Appetite { get; }

        public Forecast(string id, string headline, string effect, double demandFactor = 1, float patienceFactor = 1,
            double ingredientCostFactor = 1, double tipFactor = 1, bool ignoresHighPrices = false,
            float outageSeconds = 0, Func<Recipe, double> appetite = null)
        {
            Id = id;
            Headline = headline;
            Effect = effect;
            DemandFactor = demandFactor;
            PatienceFactor = patienceFactor;
            IngredientCostFactor = ingredientCostFactor;
            TipFactor = tipFactor;
            IgnoresHighPrices = ignoresHighPrices;
            OutageSeconds = outageSeconds;
            Appetite = appetite ?? (recipe => 1);
        }
    }
}
