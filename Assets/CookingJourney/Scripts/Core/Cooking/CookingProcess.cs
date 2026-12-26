using System;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>One piece of food being cooked. Only the heated side cooks.</summary>
    public sealed class CookingProcess
    {
        private readonly CookingCurve curve;
        private readonly float[] secondsPerSide;
        private int heatedSide;

        public CookingProcess(CookingCurve curve, int sides)
        {
            this.curve = curve ?? throw new ArgumentNullException(nameof(curve));
            if (sides < 1) throw new ArgumentOutOfRangeException(nameof(sides));
            secondsPerSide = new float[sides];
        }

        public bool CanFlip => secondsPerSide.Length > 1;
        public float HeatedSeconds => secondsPerSide[heatedSide];
        public Doneness HeatedSide => curve.Evaluate(HeatedSeconds);
        public Doneness VisibleSide => curve.Evaluate(secondsPerSide[NextSide]);
        public bool IsReady => secondsPerSide.All(seconds => curve.Evaluate(seconds) != Doneness.Raw);

        /// <summary>The worst side decides the grade.</summary>
        public FoodGrade Grade => secondsPerSide.Min(seconds => curve.Evaluate(seconds).ToGrade());

        private int NextSide => (heatedSide + 1) % secondsPerSide.Length;

        /// <param name="staysPerfect">Stops just before the food is overdone.</param>
        public void Advance(float deltaSeconds, bool staysPerfect = false)
        {
            const float margin = 0.01f;
            float seconds = secondsPerSide[heatedSide] + Math.Max(0f, deltaSeconds);
            if (staysPerfect) seconds = Math.Min(seconds, Math.Max(curve.OverdoneAt - margin, secondsPerSide[heatedSide]));
            secondsPerSide[heatedSide] = seconds;
        }

        public void Flip() => heatedSide = NextSide;
    }
}
