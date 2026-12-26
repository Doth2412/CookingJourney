using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The options, with the ways out of the game when it is opened while playing.</summary>
    public sealed class PauseScreen : GameScreen
    {
        private readonly Label title;
        private readonly Button resume;
        private readonly VisualElement waysOut;

        public PauseScreen(VisualElement root, GameSettings settings, Action restart, Action toTitle) : base(root)
        {
            title = Root.Q<Label>("pause-title");
            resume = Root.Q<Button>("resume");
            waysOut = Root.Q("pause-more");
            Bind(Root.Q<Slider>("sensitivity"), settings.Sensitivity, value => settings.Sensitivity = value);
            Bind(Root.Q<Slider>("fov"), settings.FieldOfView, value => settings.FieldOfView = value);
            Bind(Root.Q<Slider>("volume"), settings.Volume, value => settings.Volume = value);
            Bind(Root.Q<Slider>("music"), settings.MusicVolume, value => settings.MusicVolume = value);
            Bind(Root.Q<Toggle>("fullscreen"), settings.IsFullScreen, value => settings.IsFullScreen = value);
            Bind(Root.Q<Toggle>("shake"), settings.IsShakeEnabled, value => settings.IsShakeEnabled = value);
            Bind(Root.Q<Toggle>("relaxed"), settings.IsRelaxed, value => settings.IsRelaxed = value);
            Bind(Root.Q<Toggle>("vsync"), settings.IsFrameRateSynced, value => settings.IsFrameRateSynced = value);
            Bind(Root.Q<Toggle>("show-fps"), settings.IsFrameRateShown, value => settings.IsFrameRateShown = value);
            resume.clicked += Close;
            Root.Q<Button>("to-title").clicked += toTitle;
            Root.Q<Button>("quit").clicked += Application.Quit;
            Root.Q<Button>("restart").Confirm("Xóa hết và chơi lại? Bấm lần nữa", restart);
        }

        public void OpenWhilePlaying() => Open("Tạm dừng", "Chơi tiếp", true);
        public void OpenAsSettings() => Open("Cài đặt", "Xong", false);

        private void Open(string heading, string closing, bool canLeave)
        {
            title.text = heading;
            resume.text = closing;
            waysOut.EnableInClassList("hidden", !canLeave);
            Open();
        }

        private static void Bind<T>(BaseField<T> field, T value, Action<T> changed)
        {
            field.SetValueWithoutNotify(value);
            field.RegisterValueChangedCallback(change => changed(change.newValue));
        }
    }
}
