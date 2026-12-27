using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    internal static class RandomExtensions
    {
        /// <summary>Options with a larger weight come up more often.</summary>
        public static T Pick<T>(this Random random, IReadOnlyList<T> options, Func<T, double> weightOf)
        {
            double roll = random.NextDouble() * options.Sum(weightOf);
            foreach (T option in options)
            {
                roll -= weightOf(option);
                if (roll <= 0) return option;
            }
            return options[options.Count - 1];
        }
    }
}
