using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    public sealed class PauseScreen : GameScreen
    {
        private const string SensitivityKey = "sensitivity";

        public PauseScreen(VisualElement root, PlayerController player, Action restart) : base(root)
        {
            var sensitivity = Root.Q<Slider>("sensitivity");
            player.Sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
            sensitivity.SetValueWithoutNotify(player.Sensitivity);
            sensitivity.RegisterValueChangedCallback(change =>
            {
                player.Sensitivity = change.newValue;
                PlayerPrefs.SetFloat(SensitivityKey, change.newValue);
            });
            Root.Q<Button>("resume").clicked += Close;
            Root.Q<Button>("restart").clicked += restart;
            Root.Q<Button>("quit").clicked += Application.Quit;
        }
    }
}
