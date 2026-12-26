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

        /// <summary>Plucks a row of notes given in half steps above the base frequency. Negative notes are silent.</summary>
        public static AudioClip Tune(string name, int[] notes, float noteSeconds, float baseHz, float decay) =>
            Render(name, notes.Length * noteSeconds, (time, random) =>
            {
                int index = Mathf.Min((int)(time / noteSeconds), notes.Length - 1);
                if (notes[index] < 0) return 0;
                float noteTime = time - index * noteSeconds;
                float phase = 2 * Mathf.PI * baseHz * Mathf.Pow(2, notes[index] / 12f) * noteTime;
                float fadeIn = Mathf.Clamp01(noteTime * 200);
                float fadeOut = Mathf.Clamp01((noteSeconds - noteTime) * 200);
                float tone = Mathf.Sin(phase) + 0.35f * Mathf.Sin(2 * phase) + 0.15f * Mathf.Sin(3 * phase);
                return tone * Mathf.Exp(-decay * noteTime / noteSeconds) * fadeIn * fadeOut * 0.5f;
            });

        /// <summary>A kick on every other step and a hat on the rest.</summary>
        public static AudioClip Beat(string name, int steps, float stepSeconds) =>
            Render(name, steps * stepSeconds, (time, random) =>
            {
                int index = (int)(time / stepSeconds);
                float stepTime = time - index * stepSeconds;
                if (index % 4 == 0) return Mathf.Sin(2 * Mathf.PI * 60 * stepTime) * Mathf.Exp(-14 * stepTime);
                return ((float)random.NextDouble() * 2 - 1) * Mathf.Exp(-60 * stepTime) * 0.25f;
            });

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
