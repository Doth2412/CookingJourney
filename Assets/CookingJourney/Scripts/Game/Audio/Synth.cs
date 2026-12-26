using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Makes placeholder sounds from maths until the real recordings exist.</summary>
    public static class Synth
    {
        private const int SampleRate = 44100;

        public static AudioClip Tone(string name, float seconds, float startHz, float endHz, float decay) =>
            Render(name, seconds, (time, random) =>
            {
                float progress = time / seconds;
                float phase = 2 * Mathf.PI * (startHz * time + (endHz - startHz) * time * progress / 2);
                return Mathf.Sin(phase) * Mathf.Exp(-decay * progress) * 0.5f;
            });

        public static AudioClip Noise(string name, float seconds, float decay, float smoothing)
        {
            float previous = 0;
            return Render(name, seconds, (time, random) =>
            {
                previous = Mathf.Lerp((float)random.NextDouble() * 2 - 1, previous, smoothing);
                return previous * Mathf.Exp(-decay * time / seconds) * 0.6f;
            });
        }

        private static AudioClip Render(string name, float seconds, Func<float, System.Random, float> sampleAt)
        {
            var random = new System.Random(name.GetHashCode());
            var samples = new float[(int)(seconds * SampleRate)];
            for (int i = 0; i < samples.Length; i++) samples[i] = sampleAt((float)i / SampleRate, random);
            AudioClip clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
