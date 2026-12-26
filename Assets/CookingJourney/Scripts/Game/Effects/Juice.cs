using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Particles and camera shake: everything that only makes actions feel good.</summary>
    public sealed class Juice : MonoBehaviour
    {
        private const float ShakeFadeSpeed = 2.5f;
        private const float MaxShakeDegrees = 3f;

        [SerializeField] private ParticleSystem crumbs;
        [SerializeField] private Transform cameraPivot;

        private float shake;

        public bool IsShakeEnabled { get; set; } = true;

        public void Burst(Vector3 position, Color color, int count)
        {
            for (int i = 0; i < count; i++) Emit(position, Random.onUnitSphere * Random.Range(1f, 3f) + Vector3.up * 1.5f, color);
        }

        public void Spray(Vector3 position, Vector3 direction, Color color)
        {
            for (int i = 0; i < 4; i++) Emit(position, (direction + Random.insideUnitSphere * 0.15f) * 16, color);
        }

        public void Shake(float amount) => shake = Mathf.Clamp01(shake + amount);

        private void Emit(Vector3 position, Vector3 velocity, Color color)
        {
            var particle = new ParticleSystem.EmitParams
            {
                position = position,
                velocity = velocity,
                startColor = color,
                startSize = Random.Range(0.03f, 0.08f),
                startLifetime = Random.Range(0.4f, 0.9f)
            };
            crumbs.Emit(particle, 1);
        }

        private void LateUpdate()
        {
            shake = Mathf.Max(0, shake - ShakeFadeSpeed * Time.deltaTime);
            float strength = IsShakeEnabled ? shake * shake * MaxShakeDegrees : 0;
            cameraPivot.localRotation = Quaternion.Euler(
                (Mathf.PerlinNoise(Time.time * 25, 0) - 0.5f) * 2 * strength,
                (Mathf.PerlinNoise(0, Time.time * 25) - 0.5f) * 2 * strength, 0);
        }
    }
}
