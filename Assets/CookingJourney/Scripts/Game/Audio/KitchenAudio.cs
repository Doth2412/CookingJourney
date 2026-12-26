using System.Collections.Generic;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Plays short sounds with a small random pitch so that repeats do not sound the same.</summary>
    public sealed class KitchenAudio : MonoBehaviour
    {
        private const float PitchVariation = 0.06f;

        /// <summary>The same sound again within this time only makes it louder and harsher.</summary>
        private const float RepeatSeconds = 0.05f;

        [SerializeField] private SoundBank bank;
        [SerializeField] private AudioSource[] voices;

        private readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();
        private int nextVoice;

        public void Play(Sound sound, Vector3 position) => Play(bank.Find(sound), position);

        public void Greet(string customerId, Vector3 position) => Play(bank.FindVoice(customerId).hello, position);
        public void Thank(string customerId, Vector3 position) => Play(bank.FindVoice(customerId).thanks, position);
        public void Complain(string customerId, Vector3 position) => Play(bank.FindVoice(customerId).angry, position);

        private void Play(AudioClip clip, Vector3 position)
        {
            if (lastPlayed.TryGetValue(clip, out float last) && Time.unscaledTime - last < RepeatSeconds) return;
            lastPlayed[clip] = Time.unscaledTime;
            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            voice.transform.position = position;
            voice.pitch = 1 + Random.Range(-PitchVariation, PitchVariation);
            voice.clip = clip;
            voice.Play();
        }
    }
}
