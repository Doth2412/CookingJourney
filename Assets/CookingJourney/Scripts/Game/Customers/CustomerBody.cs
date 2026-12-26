using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>
    /// Moves the loose parts of a bean by code. There is no rig: hands, feet and eyes are separate meshes,
    /// and mood shows in how they are held.
    /// </summary>
    public sealed class CustomerBody
    {
        private const float RefuseSeconds = 0.5f;
        private const float FootTapFrom = 0.3f;
        private const float CrossArmsFrom = 0.55f;
        private const float BlushFrom = 0.5f;
        private const float PoseSpeed = 9f;

        private static readonly Color Furious = new Color(1f, 0.42f, 0.36f);

        private readonly Transform root;
        private readonly Renderer skin;
        private readonly Part leftHand;
        private readonly Part rightHand;
        private readonly Part leftFoot;
        private readonly Part rightFoot;
        private readonly Transform eyes;
        private readonly float phase = Random.Range(0f, 10f);

        private float refuseTimeLeft;
        private float blinkIn;
        private float crossedArms;

        public CustomerBody(Transform model)
        {
            root = model;
            skin = model.Find("Body").GetComponent<Renderer>();
            eyes = model.Find("Eyes");
            leftHand = new Part(model.Find("HandL"));
            rightHand = new Part(model.Find("HandR"));
            leftFoot = new Part(model.Find("FootL"));
            rightFoot = new Part(model.Find("FootR"));
            ScheduleBlink();
        }

        public void Refuse() => refuseTimeLeft = RefuseSeconds;

        public void Walk(bool isHappy)
        {
            float step = Time.time * 13 + phase;
            float swing = Mathf.Sin(step);
            leftFoot.Set(new Vector3(0, Mathf.Max(0, Mathf.Cos(step)) * 0.1f, swing * 0.16f));
            rightFoot.Set(new Vector3(0, Mathf.Max(0, -Mathf.Cos(step)) * 0.1f, -swing * 0.16f));
            float lift = isHappy ? 0.75f : 0;
            leftHand.Set(new Vector3(0, lift, -swing * 0.13f));
            rightHand.Set(new Vector3(0, lift, swing * 0.13f));
            root.localPosition = Vector3.up * (Mathf.Abs(swing) * (isHappy ? 0.12f : 0.05f));
            root.localRotation = Quaternion.Euler(4, 0, swing * 4);
            root.localScale = Vector3.one;
            Blink(1);
            skin.material.color = Color.white;
        }

        /// <param name="anger">From 0, just arrived, to 1, about to leave.</param>
        public void Wait(float anger)
        {
            float time = Time.time + phase;
            float breath = Mathf.Sin(time * Mathf.Lerp(2.2f, 7, anger)) * Mathf.Lerp(0.012f, 0.022f, anger);
            root.localScale = new Vector3(1 - breath, 1 + breath, 1 - breath);
            root.localPosition = Vector3.zero;
            root.localRotation = Quaternion.Euler(0, SwingWhenRefusing() + Mathf.Sin(time * 0.7f) * Mathf.Lerp(7, 2, anger), 0);

            float tap = anger > FootTapFrom ? Mathf.Max(0, Mathf.Sin(time * Mathf.Lerp(9, 18, anger))) * 0.05f : 0;
            leftFoot.Set(Vector3.zero);
            rightFoot.Set(Vector3.up * tap);

            crossedArms = Mathf.MoveTowards(crossedArms, anger > CrossArmsFrom ? 1 : 0, PoseSpeed * 0.4f * Time.deltaTime);
            float sway = Mathf.Sin(time * 2.2f) * 0.015f;
            leftHand.Set(Vector3.Lerp(Vector3.up * sway, leftHand.Towards(-0.1f, 0.1f, 0.3f), crossedArms));
            rightHand.Set(Vector3.Lerp(Vector3.up * sway, rightHand.Towards(0.1f, 0.03f, 0.34f), crossedArms));

            Blink(Mathf.Lerp(1, 0.62f, Mathf.InverseLerp(FootTapFrom, 1, anger)));
            skin.material.color = Color.Lerp(Color.white, Furious, Mathf.InverseLerp(BlushFrom, 1, anger));
        }

        private float SwingWhenRefusing()
        {
            refuseTimeLeft = Mathf.Max(0, refuseTimeLeft - Time.deltaTime);
            return refuseTimeLeft > 0 ? Mathf.Sin(Time.time * 45) * 18 : 0;
        }

        private void Blink(float openness)
        {
            const float blinkSeconds = 0.12f;
            blinkIn -= Time.deltaTime;
            if (blinkIn < -blinkSeconds) ScheduleBlink();
            eyes.localScale = new Vector3(1, blinkIn < 0 ? 0.1f : openness, 1);
        }

        private void ScheduleBlink() => blinkIn = Random.Range(1.5f, 5f);

        /// <summary>A loose limb that moves around the place the model gave it.</summary>
        private readonly struct Part
        {
            private readonly Transform transform;
            private readonly Vector3 rest;

            public Part(Transform transform)
            {
                this.transform = transform;
                rest = transform.localPosition;
            }

            public void Set(Vector3 offset) => transform.localPosition = rest + offset;

            /// <summary>The offset that brings the limb to this place in front of the body.</summary>
            public Vector3 Towards(float x, float lift, float forward) => new Vector3(x - rest.x, lift, forward);
        }
    }
}
