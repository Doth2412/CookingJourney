using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Counts frames, and keeps the slowest one because that is the stutter the player feels.</summary>
    public sealed class FrameRateMeter
    {
        private const float WindowSeconds = 0.5f;

        private int frames;
        private float elapsed;
        private float slowest;

        public string Text { get; private set; } = "";

        public void Tick(float deltaSeconds)
        {
            frames++;
            elapsed += deltaSeconds;
            slowest = Mathf.Max(slowest, deltaSeconds);
            if (elapsed < WindowSeconds) return;
            Text = $"{frames / elapsed:0} FPS  (khung chậm nhất {slowest * 1000:0} ms)";
            frames = 0;
            elapsed = 0;
            slowest = 0;
        }
    }
}
