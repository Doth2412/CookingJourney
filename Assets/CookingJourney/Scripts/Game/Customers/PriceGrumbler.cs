using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Someone who walks in, sees the prices, shakes their head and walks out again.</summary>
    public sealed class PriceGrumbler : MonoBehaviour
    {
        private const float GrumbleSeconds = 1.3f;
        private const float Anger = 0.9f;

        private CustomerBody body;
        private Walker walker;
        private Vector3 door;
        private Action grumbled;
        private float grumbleTimeLeft = GrumbleSeconds;
        private bool isLeaving;

        public Vector3 HeadPosition { get; private set; }

        public void Enter(CustomerLook look, Vector3 stop, Action onGrumble)
        {
            door = transform.position;
            HeadPosition = stop + Vector3.up * look.bubbleHeight;
            grumbled = onGrumble;
            body = new CustomerBody(Instantiate(look.model, transform, false).transform);
            walker = new Walker(transform);
            walker.GoTo(stop);
        }

        private void Update()
        {
            if (walker.Step()) body.Walk(isHappy: false);
            else if (isLeaving) Destroy(gameObject);
            else Grumble();
        }

        private void Grumble()
        {
            if (grumbled != null)
            {
                body.Refuse();
                grumbled();
                grumbled = null;
            }
            body.Wait(Anger);
            grumbleTimeLeft -= Time.deltaTime;
            if (grumbleTimeLeft > 0) return;
            isLeaving = true;
            walker.GoTo(door);
        }
    }
}
