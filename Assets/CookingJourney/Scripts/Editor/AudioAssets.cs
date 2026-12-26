using System;
using System.IO;
using System.Linq;
using CookingJourney.Game;
using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>Finds the recordings that ArtSource rendered, and lists them for the game.</summary>
    public static class AudioAssets
    {
        public const string Folder = KitchenAssets.Root + "/Audio/";

        private static readonly string[] Customers =
            { "neighbour", "hurried", "mr-bay", "tourists", "reviewer", "celebrity", "robot", "alien", "future-self" };
        private static readonly string[] Songs = { "Act1", "Act2", "Act3", "Act4", "Epilogue" };

        public static AudioClip Effect(string name) => Load($"Sfx/{name}.wav");

        public static SoundBank FillBank(SoundBank bank) => bank
            .SetArray("sounds", Enum.GetNames(typeof(Sound)).Select(Effect).ToArray())
            .SetArray("voices", Customers, (element, id) =>
            {
                string file = id.Replace('-', '_');
                element.FindPropertyRelative("customerId").stringValue = id;
                element.FindPropertyRelative("hello").objectReferenceValue = Load($"Voices/{file}_Hello.wav");
                element.FindPropertyRelative("thanks").objectReferenceValue = Load($"Voices/{file}_Thanks.wav");
                element.FindPropertyRelative("angry").objectReferenceValue = Load($"Voices/{file}_Angry.wav");
            })
            .SetArray("songs", Songs, (element, song) =>
            {
                foreach (string layer in new[] { "Bed", "Drums", "Melody", "Sparkle" })
                    element.FindPropertyRelative(layer.ToLowerInvariant()).objectReferenceValue =
                        AssetDatabase.LoadAssetAtPath<AudioClip>($"{Folder}Music/{song}_{layer}.ogg");
            });

        private static AudioClip Load(string path)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Folder + path);
            return clip != null ? clip : throw new FileNotFoundException($"Render {path} with ArtSource/export_audio.py first.");
        }
    }
}
