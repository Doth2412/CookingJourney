using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A looping tune in layers. A longer perfect streak brings in more instruments.</summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const float BeatSeconds = 0.5f;
        private const float FadeSpeed = 0.8f;
        private const float LayerVolume = 0.16f;

        // Notes in half steps above A2, one per half beat. -1 is silence.
        private static readonly int[] Bass = { 0, -1, 0, -1, 5, -1, 5, -1, 7, -1, 7, -1, 5, -1, 3, -1 };
        private static readonly int[] Chords = { 12, 16, 19, 16, 17, 21, 24, 21, 19, 23, 26, 23, 17, 21, 24, 19 };
        private static readonly int[] Melody = { 24, -1, 28, 31, -1, 29, 28, -1, 26, -1, 31, 28, -1, 24, 26, -1 };

        /// <summary>The streak that brings in each layer.</summary>
        private static readonly int[] StreakNeeded = { 0, 0, 3, 7 };

        private GameSession session;
        private AudioSource[] layers;

        public void Construct(GameSession gameSession)
        {
            session = gameSession;
            layers = new[]
            {
                AddLayer(Synth.Tune("Bass", Bass, BeatSeconds / 2, 110, 2)),
                AddLayer(Synth.Beat("Drums", Bass.Length, BeatSeconds / 2)),
                AddLayer(Synth.Tune("Chords", Chords, BeatSeconds / 2, 110, 4)),
                AddLayer(Synth.Tune("Melody", Melody, BeatSeconds / 2, 110, 3))
            };
            foreach (AudioSource layer in layers) layer.Play();
        }

        private AudioSource AddLayer(AudioClip clip)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.volume = 0;
            return source;
        }

        private void Update()
        {
            if (session == null) return;
            for (int i = 0; i < layers.Length; i++)
                layers[i].volume = Mathf.MoveTowards(layers[i].volume, IsHeard(i) ? LayerVolume : 0, FadeSpeed * LayerVolume * Time.unscaledDeltaTime);
        }

        private bool IsHeard(int layer)
        {
            if (session.Campaign.IsEpilogue) return layer == 2;
            if (session.Day.Phase != DayPhase.Service) return layer == 0;
            return session.Day.Shift.Streak.Count >= StreakNeeded[layer];
        }
    }
}
