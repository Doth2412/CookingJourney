using System;
using System.Globalization;

namespace CookingJourney.Core
{
    public static class MoneyFormat
    {
        private static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

        public static string Format(double amount)
        {
            double value = Math.Abs(amount);
            string sign = amount < 0 ? "-" : "";
            if (value < 1000)
            {
                string pattern = value < 100 ? "0.##" : "0";
                return sign + "$" + value.ToString(pattern, CultureInfo.InvariantCulture);
            }

            int suffix = 0;
            while (value >= 999.95 && suffix < Suffixes.Length - 1)
            {
                value /= 1000;
                suffix++;
            }
            return sign + "$" + value.ToString("0.#", CultureInfo.InvariantCulture) + Suffixes[suffix];
        }
    }
}
