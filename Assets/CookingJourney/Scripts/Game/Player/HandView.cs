using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Lets what the player holds lag behind the view a little, so that it feels heavy.</summary>
    public sealed class HandView : MonoBehaviour
    {
        private const float SwayPerDegree = 0.0022f;
        private const float MaxSway = 0.045f;
        private const float FollowSpeed = 10f;
        private const float StepHeight = 0.012f;

        [SerializeField] private Transform eye;

        private Vector3 rest;
        private Vector3 lastPosition;
        private Quaternion lastRotation;
        private float walked;

        private void Awake()
        {
            rest = transform.localPosition;
            lastPosition = eye.position;
            lastRotation = eye.rotation;
        }

        private void LateUpdate()
        {
            Vector3 turned = (Quaternion.Inverse(lastRotation) * eye.rotation).eulerAngles;
            var sway = new Vector3(-Mathf.DeltaAngle(0, turned.y), Mathf.DeltaAngle(0, turned.x), 0) * SwayPerDegree;
            walked += Vector3.Distance(lastPosition, eye.position);
            Vector3 step = Vector3.up * (Mathf.Sin(walked * 5) * StepHeight);
            Vector3 target = rest + Vector3.ClampMagnitude(sway, MaxSway) + step;
            transform.localPosition = Vector3.Lerp(transform.localPosition, target, FollowSpeed * Time.deltaTime);
            lastPosition = eye.position;
            lastRotation = eye.rotation;
        }
    }
}
