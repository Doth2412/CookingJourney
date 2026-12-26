using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The talk of many people. It grows with the number of customers.</summary>
    public sealed class CrowdMurmur : MonoBehaviour
    {
        private const float FullCrowd = 14;
        private const float MaxVolume = 0.35f;
        private const float FadePerSecond = 0.15f;

        [SerializeField] private AudioSource source;
        [SerializeField] private CustomerLine customers;

        private void Update()
        {
            float target = MaxVolume * Mathf.Clamp01((customers.WaitingCount - 1) / FullCrowd);
            source.volume = Mathf.MoveTowards(source.volume, target, FadePerSecond * Time.deltaTime);
        }
    }
}
