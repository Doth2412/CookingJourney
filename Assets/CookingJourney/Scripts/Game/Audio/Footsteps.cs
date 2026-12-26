using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>One step for each stride the player walks.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class Footsteps : MonoBehaviour
    {
        private const float Stride = 1.1f;

        [SerializeField] private KitchenAudio kitchenAudio;

        private CharacterController body;
        private float walked;

        private void Awake() => body = GetComponent<CharacterController>();

        private void Update()
        {
            Vector3 velocity = body.velocity;
            velocity.y = 0;
            walked += velocity.magnitude * Time.deltaTime;
            if (walked < Stride) return;
            walked = 0;
            kitchenAudio.Play(Sound.Step, transform.position);
        }
    }
}
