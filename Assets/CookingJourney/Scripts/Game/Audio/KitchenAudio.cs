using System.Collections.Generic;
using UnityEngine;

namespace CookingJourney.Game
{
    public enum Sound { Pick, Place, Flip, Perfect, Trash, Bell, Cash, Cheer, Refuse, Buy }

    /// <summary>Plays short sounds with a small random pitch so that repeats do not sound the same.</summary>
    public sealed class KitchenAudio : MonoBehaviour
    {
        private const float PitchVariation = 0.08f;

        [SerializeField] private AudioSource[] voices;
        [SerializeField] private AudioSource[] sizzles;

        private Dictionary<Sound, AudioClip> clips;
        private int nextVoice;

        private void Awake()
        {
            clips = new Dictionary<Sound, AudioClip>
            {
                [Sound.Pick] = Synth.Tone("Pick", 0.08f, 500, 750, 4),
                [Sound.Place] = Synth.Tone("Place", 0.1f, 260, 140, 5),
                [Sound.Flip] = Synth.Noise("Flip", 0.18f, 5, 0.6f),
                [Sound.Perfect] = Synth.Tone("Perfect", 0.35f, 1760, 1760, 6),
                [Sound.Trash] = Synth.Noise("Trash", 0.3f, 5, 0.9f),
                [Sound.Bell] = Synth.Tone("Bell", 0.9f, 1320, 1310, 5),
                [Sound.Cash] = Synth.Tone("Cash", 0.18f, 900, 1200, 4),
                [Sound.Cheer] = Synth.Tone("Cheer", 0.3f, 880, 1760, 3),
                [Sound.Refuse] = Synth.Tone("Refuse", 0.35f, 220, 120, 2),
                [Sound.Buy] = Synth.Tone("Buy", 0.25f, 660, 1320, 3)
            };
            AudioClip sizzle = Synth.Noise("Sizzle", 2f, 0, 0.15f);
            foreach (AudioSource source in sizzles) source.clip = sizzle;
        }

        public void Play(Sound sound, Vector3 position)
        {
            AudioSource voice = voices[nextVoice];
            nextVoice = (nextVoice + 1) % voices.Length;
            voice.transform.position = position;
            voice.pitch = 1 + Random.Range(-PitchVariation, PitchVariation);
            voice.PlayOneShot(clips[sound]);
        }
    }
}
