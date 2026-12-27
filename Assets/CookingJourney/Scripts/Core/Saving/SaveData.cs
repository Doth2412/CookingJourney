using System;

namespace CookingJourney.Core
{
    [Serializable]
    public sealed class StockItem
    {
        public string Id;
        public int Count;
    }

    /// <summary>Plain data written to disk. Fields are public so that any serializer can use them.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version;
        public int Day;
        public double Money;
        public double Debt;
        public string Forecast;
        public int PriceTier;

        /// <summary>The stars of the restaurant. Zero in saves from before there were stars.</summary>
        public double Rating;
        public int ServedYesterday;
        public int Act;
        public int ActStartDay;
        public int EndlessLevel;
        public Ending Ending;
        public int TotalServed;
        public int TotalPerfect;
        public double TotalEarned;
        public string[] Upgrades;
        public string[] Menu;
        public StockItem[] Stock;
    }

    public interface ISaveStore
    {
        /// <summary>Returns null when there is no usable save.</summary>
        SaveData Load();
        void Save(SaveData data);
        void Delete();
    }
}
