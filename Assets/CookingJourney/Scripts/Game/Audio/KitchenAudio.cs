using System.Collections.Generic;
using UnityEngine;

namespace CookingJourney.Game
{
    public enum Sound { Pick, Place, Flip, Perfect, Trash, Bell, Cash, Cheer, Refuse, Buy, Throw, Splat, Shot, Spray, Season, Done, Knock, Break, Demolish }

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
                [Sound.Buy] = Synth.Tone("Buy", 0.25f, 660, 1320, 3),
                [Sound.Throw] = Synth.Noise("Throw", 0.22f, 3, 0.8f),
                [Sound.Splat] = Synth.Noise("Splat", 0.25f, 6, 0.85f),
                [Sound.Shot] = Synth.Tone("Shot", 0.14f, 420, 70, 4),
                [Sound.Spray] = Synth.Noise("Spray", 0.1f, 2, 0.4f),
                [Sound.Season] = Synth.Tone("Season", 0.3f, 1040, 1560, 3),
                [Sound.Done] = Synth.Tone("Done", 0.16f, 520, 780, 3),
                [Sound.Knock] = Synth.Tone("Knock", 0.12f, 180, 90, 5),
                [Sound.Break] = Synth.Tone("Break", 0.6f, 500, 90, 2),
                [Sound.Demolish] = Synth.Noise("Demolish", 1.6f, 4, 0.96f)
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
