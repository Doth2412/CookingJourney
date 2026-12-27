using System;

namespace CookingJourney.Core
{
    /// <summary>One notch of the price dial. Low prices draw a crowd, high ones scare people off at the door.</summary>
    public sealed class PriceTier
    {
        public string Name { get; }
        public double PriceFactor { get; }
        public double DemandFactor { get; }

        /// <summary>The share of people who leave when they see the prices of a three-star restaurant.</summary>
        public double WalkOutChance { get; }

        public PriceTier(string name, double priceFactor, double demandFactor, double walkOutChance)
        {
            Name = name;
            PriceFactor = priceFactor;
            DemandFactor = demandFactor;
            WalkOutChance = walkOutChance;
        }
    }

    /// <summary>Counts perfect dishes in a row.</summary>
    public sealed class PerfectStreak
    {
        private const double BonusPerDish = 0.05;
        private const double MaxBonus = 0.5;

        public int Count { get; private set; }
        public double Bonus => Math.Min(Count * BonusPerDish, MaxBonus);

        public void Register(FoodGrade grade)
        {
            if (grade == FoodGrade.Perfect) Count++;
            else if (grade != FoodGrade.Okay) Break();
        }

        public void Break() => Count = 0;
    }

    public readonly struct Sale
    {
        public double Price { get; }
        public double Tip { get; }
        public double Total => Price + Tip;

        public Sale(double price, double tip)
        {
            Price = price;
            Tip = tip;
        }
    }

    public static class SaleCalculator
    {
        private const double PerfectTip = 0.2;
        private const double OverdonePayment = 0.7;
        private const float FastServiceThreshold = 0.5f;

        public static Sale Calculate(double listPrice, FoodGrade grade, float patienceLeft,
            double fastTipRate, double streakBonus, double tipFactor)
        {
            switch (grade)
            {
                case FoodGrade.Rejected: return new Sale(0, 0);
                case FoodGrade.Overdone: return new Sale(listPrice * OverdonePayment, 0);
                case FoodGrade.Okay: return new Sale(listPrice, listPrice * streakBonus);
                default:
                    double tipRate = PerfectTip + (patienceLeft > FastServiceThreshold ? fastTipRate : 0);
                    return new Sale(listPrice, listPrice * (tipRate * tipFactor + streakBonus));
            }
        }
    }
}
