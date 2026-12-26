using System;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Game
{
    public enum Sound
    {
        Pick, Place, Flip, Perfect, Trash, Bell, Cash, Cheer, Refuse, Buy, Throw, Splat, Shot, Spray, Season, Done, Knock, Break,
        Demolish, Click, Paper, Door, Step, Chase
    }

    /// <summary>All recordings of the game. To replace one, replace its file in the Audio folder.</summary>
    public sealed class SoundBank : ScriptableObject
    {
        [Serializable]
        public struct Voice
        {
            public string customerId;
            public AudioClip hello;
            public AudioClip thanks;
            public AudioClip angry;
        }

        /// <summary>One piece of music, in layers of the same length.</summary>
        [Serializable]
        public struct Song
        {
            public AudioClip bed;
            public AudioClip drums;
            public AudioClip melody;
            public AudioClip sparkle;
        }

        [Tooltip("In the order of the Sound enum.")]
        [SerializeField] private AudioClip[] sounds;
        [SerializeField] private Voice[] voices;
        [Tooltip("One per act, then the epilogue.")]
        [SerializeField] private Song[] songs;

        public AudioClip Find(Sound sound) => sounds[(int)sound];
        public Voice FindVoice(string customerId) => voices.First(voice => voice.customerId == customerId);
        public Song SongOf(int act) => songs[act];
        public Song Epilogue => songs[songs.Length - 1];
    }
}
