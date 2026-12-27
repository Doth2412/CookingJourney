using System;

namespace CookingJourney.Core
{
    /// <summary>
    /// What the town thinks of the restaurant, from one to five stars. Good stars bring more people who mind high prices less,
    /// so a good name can be earned with fair prices and spent on high ones.
    /// </summary>
    public sealed class Reputation
    {
        public const double StartingStars = 3;
        private const double WorstStars = 1;
        private const double BestStars = 5;

        /// <summary>How far one usual day moves the stars towards what its customers thought.</summary>
        private const double DailyShare = 0.5;

        public Reputation(double stars) => Stars = stars > 0 ? Clamp(stars) : StartingStars;

        public double Stars { get; private set; }

        /// <summary>One at three stars, and half as many people again for every star more.</summary>
        public double TrafficFactor => Math.Pow(1.5, Stars - StartingStars);

        public event Action Changed;

        /// <summary>The share of people who look at the prices and leave.</summary>
        public double WalkOutChance(PriceTier tier, Forecast forecast)
        {
            if (forecast.IgnoresHighPrices) return 0;
            double sensitivity = 1 - (Stars - StartingStars) * 0.3;
            return Math.Min(0.9, tier.WalkOutChance * sensitivity);
        }

        /// <summary>Everyone who comes to this shift leaves a review. One review counts less when many people come.</summary>
        public void Follow(ServiceShift shift, DayLedger ledger, double priceFactor, double traffic)
        {
            double weight = 1 - Math.Pow(1 - DailyShare, 1 / Math.Max(1, traffic));
            void Review(double stars)
            {
                ledger.RecordReview(stars);
                Stars = Clamp(Stars + (stars - Stars) * weight);
                Changed?.Invoke();
            }
            shift.OrderServed += (order, sale, grade) => 
                Review(StarsFor(grade, order.Customer.FixedPrice.HasValue ? 1 : priceFactor));
            shift.CustomerLeft += order => Review(WorstStars);
            shift.CustomerPutOff += customer => Review(WorstStars);
        }

        /// <summary>The same burger tastes better when it was cheap.</summary>
        public static double StarsFor(FoodGrade grade, double priceFactor)
        {
            const double starsPerPrice = 5;
            double taste = grade == FoodGrade.Perfect ? 5 : grade == FoodGrade.Okay ? 4 : 2;
            return Clamp(taste + (1 - priceFactor) * starsPerPrice);
        }

        private static double Clamp(double stars) => Math.Max(WorstStars, Math.Min(BestStars, stars));
    }
}
