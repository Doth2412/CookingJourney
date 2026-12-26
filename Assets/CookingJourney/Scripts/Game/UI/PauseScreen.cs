using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    public sealed class PauseScreen : GameScreen
    {
        public PauseScreen(VisualElement root, GameSettings settings, Action restart) : base(root)
        {
            Bind(Root.Q<Slider>("sensitivity"), settings.Sensitivity, value => settings.Sensitivity = value);
            Bind(Root.Q<Slider>("fov"), settings.FieldOfView, value => settings.FieldOfView = value);
            Bind(Root.Q<Slider>("volume"), settings.Volume, value => settings.Volume = value);
            Bind(Root.Q<Toggle>("shake"), settings.IsShakeEnabled, value => settings.IsShakeEnabled = value);
            Bind(Root.Q<Toggle>("relaxed"), settings.IsRelaxed, value => settings.IsRelaxed = value);
            Bind(Root.Q<Toggle>("vsync"), settings.IsFrameRateSynced, value => settings.IsFrameRateSynced = value);
            Bind(Root.Q<Toggle>("show-fps"), settings.IsFrameRateShown, value => settings.IsFrameRateShown = value);
            Root.Q<Button>("resume").clicked += Close;
            Root.Q<Button>("quit").clicked += Application.Quit;
            BindRestart(Root.Q<Button>("restart"), restart);
        }

        private static void Bind<T>(BaseField<T> field, T value, Action<T> changed)
        {
            field.SetValueWithoutNotify(value);
            field.RegisterValueChangedCallback(change => changed(change.newValue));
        }

        /// <summary>Asks once more, because this deletes the save.</summary>
        private void BindRestart(Button button, Action restart)
        {
            const string question = "Xóa hết và chơi lại? Bấm lần nữa";
            string label = button.text;
            button.clicked += () =>
            {
                if (button.text == question) restart();
                else button.text = question;
            };
            Toggled += () => button.text = label;
        }
    }
}
