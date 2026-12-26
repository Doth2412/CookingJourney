using System.Collections.Generic;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Each act has its own song in layers. A longer perfect streak brings in more instruments.</summary>
    public sealed class MusicPlayer : MonoBehaviour
    {
        private const float FadeSeconds = 1.2f;
        private const float LayerVolume = 0.5f;
        private const double StartDelay = 0.1;
        private const int MelodyStreak = 3;
        private const int SparkleStreak = 7;

        [SerializeField] private SoundBank bank;
        [SerializeField] private AudioSource bed;
        [SerializeField] private AudioSource drums;
        [SerializeField] private AudioSource melody;
        [SerializeField] private AudioSource sparkle;

        private GameSession session;
        private AudioClip playing;

        /// <summary>From 0 to 1, chosen by the player.</summary>
        public float Volume { get; set; } = 1;

        /// <summary>The title plays the whole song.</summary>
        public bool IsTitle { get; set; }

        private IEnumerable<AudioSource> Layers => new[] { bed, drums, melody, sparkle };

        public void Construct(GameSession gameSession) => session = gameSession;

        private void Update()
        {
            if (session == null) return;
            SoundBank.Song song = session.Campaign.IsEpilogue ? bank.Epilogue : bank.SongOf(session.Campaign.ActIndex);
            bool isRightSong = playing == song.bed;
            Fade(bed, isRightSong);
            Fade(drums, isRightSong && (IsTitle || IsServing));
            Fade(melody, isRightSong && (IsTitle || session.Campaign.IsEpilogue || HasStreak(MelodyStreak)));
            Fade(sparkle, isRightSong && (IsTitle || HasStreak(SparkleStreak)));
            if (!isRightSong && bed.volume <= 0) Begin(song);
        }

        private bool IsServing => session.Day.Phase == DayPhase.Service && !session.Campaign.IsEpilogue;

        private bool HasStreak(int count) => IsServing && session.Day.Shift.Streak.Count >= count;

        private void Fade(AudioSource layer, bool isHeard)
        {
            float target = isHeard ? LayerVolume * Volume : 0;
            layer.volume = Mathf.MoveTowards(layer.volume, target, LayerVolume / FadeSeconds * Time.unscaledDeltaTime);
        }

        /// <summary>All layers start on the same tick of the audio clock, or they would drift apart.</summary>
        private void Begin(SoundBank.Song song)
        {
            playing = song.bed;
            (bed.clip, drums.clip, melody.clip, sparkle.clip) = (song.bed, song.drums, song.melody, song.sparkle);
            double start = AudioSettings.dspTime + StartDelay;
            foreach (AudioSource layer in Layers)
                if (layer.clip != null) layer.PlayScheduled(start);
        }
    }
}
