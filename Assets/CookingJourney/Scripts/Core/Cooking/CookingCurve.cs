using System;

namespace CookingJourney.Core
{
    /// <summary>The seconds at which a side reaches each level of doneness.</summary>
    public sealed class CookingCurve
    {
        public float OkayAt { get; }
        public float PerfectAt { get; }
        public float OverdoneAt { get; }
        public float BurntAt { get; }

        public CookingCurve(float okayAt, float perfectAt, float overdoneAt, float burntAt)
        {
            if (!(0 < okayAt && okayAt <= perfectAt && perfectAt < overdoneAt && overdoneAt < burntAt))
                throw new ArgumentException("Cooking times must increase.");
            OkayAt = okayAt;
            PerfectAt = perfectAt;
            OverdoneAt = overdoneAt;
            BurntAt = burntAt;
        }

        public Doneness Evaluate(float seconds)
        {
            if (seconds < OkayAt) return Doneness.Raw;
            if (seconds < PerfectAt) return Doneness.Okay;
            if (seconds < OverdoneAt) return Doneness.Perfect;
            return seconds < BurntAt ? Doneness.Overdone : Doneness.Burnt;
        }
    }
}
