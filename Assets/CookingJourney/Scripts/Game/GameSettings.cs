using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Player options. They are kept apart from the save, so a new game does not reset them.</summary>
    public sealed class GameSettings
    {
        private const float RelaxedPatience = 1.5f;

        private readonly PlayerController player;
        private readonly Camera camera;
        private readonly Juice juice;
        private readonly DayCycle day;

        public GameSettings(PlayerController player, Camera camera, Juice juice, DayCycle day)
        {
            this.player = player;
            this.camera = camera;
            this.juice = juice;
            this.day = day;
            Apply();
        }

        public float Sensitivity { get => Read("sensitivity", 1); set => Write("sensitivity", value); }
        public float FieldOfView { get => Read("fov", 70); set => Write("fov", value); }
        public float Volume { get => Read("volume", 0.8f); set => Write("volume", value); }
        public bool IsShakeEnabled { get => Read("shake", 1) > 0; set => Write("shake", value ? 1 : 0); }
        public bool IsRelaxed { get => Read("relaxed", 0) > 0; set => Write("relaxed", value ? 1 : 0); }
        public bool IsFrameRateShown { get => Read("show-fps", 0) > 0; set => Write("show-fps", value ? 1 : 0); }
        public bool IsFrameRateSynced { get => Read("vsync", 1) > 0; set => Write("vsync", value ? 1 : 0); }

        private static float Read(string key, float fallback) => PlayerPrefs.GetFloat(key, fallback);

        private void Write(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            Apply();
        }

        private void Apply()
        {
            player.Sensitivity = Sensitivity;
            camera.fieldOfView = FieldOfView;
            AudioListener.volume = Volume;
            juice.IsShakeEnabled = IsShakeEnabled;
            day.PatienceSetting = IsRelaxed ? RelaxedPatience : 1;
            ApplyFrameRate();
        }

        /// <summary>One frame per screen refresh. The editor ignores vsync, so it also needs the frame limit.</summary>
        private void ApplyFrameRate()
        {
            QualitySettings.vSyncCount = IsFrameRateSynced ? 1 : 0;
            Application.targetFrameRate = IsFrameRateSynced ? Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value) : -1;
        }
    }
}
