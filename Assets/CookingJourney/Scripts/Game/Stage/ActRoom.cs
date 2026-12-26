using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>What a room means to the rest of the scene: its light, its entrance and its picture for the title.</summary>
    [RequireComponent(typeof(RestaurantPart))]
    public sealed class ActRoom : MonoBehaviour
    {
        /// <summary>The colours of the sky, the sun, and the light from above, around and below.</summary>
        [Serializable]
        public struct Mood
        {
            public Color sky;
            public Color sun;
            public float sunIntensity;
            public Color above;
            public Color around;
            public Color below;
        }

        [Serializable]
        public struct Shot
        {
            public Vector3 from;
            public Vector3 lookAt;
        }

        [SerializeField] private Mood light;
        [SerializeField] private Transform door;
        [SerializeField] private Shot titleShot;

        public Mood Light => light;
        public Transform Door => door;
        public Shot TitleShot => titleShot;
        public RestaurantPart Part => GetComponent<RestaurantPart>();
    }
}
