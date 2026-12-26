using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Makes a part hop to the beat, such as a musician.</summary>
    public sealed class Bouncer : MonoBehaviour
    {
        [SerializeField] private float height = 0.08f;
        [SerializeField] private float speed = 6f;
        [SerializeField] private float phase;

        private Vector3 rest;

        private void Awake() => rest = transform.localPosition;

        private void Update() => transform.localPosition = rest + Vector3.up * (Mathf.Abs(Mathf.Sin(Time.time * speed + phase)) * height);
    }
}
