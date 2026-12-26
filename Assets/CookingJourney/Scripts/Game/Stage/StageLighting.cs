using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The sun and the sky of each act.</summary>
    public sealed class StageLighting : MonoBehaviour
    {
        [Serializable]
        private struct Mood
        {
            public Color sky;
            public Color sun;
            public float sunIntensity;
            public Color above;
            public Color around;
            public Color below;
        }

        [SerializeField] private Light sun;
        [SerializeField] private Camera playerCamera;
        [Tooltip("One entry per act.")]
        [SerializeField] private Mood[] moods;

        public void Show(int stage)
        {
            Mood mood = moods[stage];
            playerCamera.backgroundColor = mood.sky;
            sun.color = mood.sun;
            sun.intensity = mood.sunIntensity;
            RenderSettings.ambientSkyColor = mood.above;
            RenderSettings.ambientEquatorColor = mood.around;
            RenderSettings.ambientGroundColor = mood.below;
        }
    }
}
