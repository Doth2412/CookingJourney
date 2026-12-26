using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>First-person walking and looking.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        private const float DegreesPerPixel = 0.1f;
        private const float MaxPitch = 85f;
        private const float GroundingSpeed = -4f;

        [SerializeField] private Transform head;

        private CharacterController body;
        private PlayerInputReader input;
        private float pitch;
        private Vector3 startPosition;
        private bool hasControl;

        public float WalkSpeed { get; set; } = 3.5f;
        public float Sensitivity { get; set; } = 1f;

        /// <summary>False while a menu is open. Also frees the mouse cursor.</summary>
        public bool HasControl
        {
            get => hasControl;
            set
            {
                hasControl = value;
                Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !value;
            }
        }

        private void Awake()
        {
            body = GetComponent<CharacterController>();
            input = new PlayerInputReader();
        }

        private void Start() => startPosition = transform.position;

        public void ReturnToStart()
        {
            body.enabled = false;
            transform.SetPositionAndRotation(startPosition, Quaternion.identity);
            body.enabled = true;
            pitch = 0;
        }

        private void Update()
        {
            if (!HasControl) return;
            Turn(input.Look * (DegreesPerPixel * Sensitivity));
            Walk(input.Move);
        }

        private void Turn(Vector2 degrees)
        {
            pitch = Mathf.Clamp(pitch - degrees.y, -MaxPitch, MaxPitch);
            head.localRotation = Quaternion.Euler(pitch, 0, 0);
            transform.Rotate(0, degrees.x, 0);
        }

        private void Walk(Vector2 direction)
        {
            Vector3 velocity = (transform.right * direction.x + transform.forward * direction.y) * WalkSpeed;
            velocity.y = GroundingSpeed;
            body.Move(velocity * Time.deltaTime);
        }
    }
}
