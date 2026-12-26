using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>
    /// One model of an ingredient. Its parts are found by name: TintTop and TintBottom show doneness,
    /// Fill rises in a cup, Base and Lid are the two halves of a bun.
    /// </summary>
    public sealed class FoodModel
    {
        private const float ColorBlendSpeed = 5f;

        private readonly Renderer top;
        private readonly Renderer bottom;
        private readonly Transform fill;
        private readonly Transform bunBase;
        private readonly Transform bunLid;
        private readonly Color rawColor;

        public Transform Root { get; }
        public float Height { get; }

        public FoodModel(FoodLook.Entry entry, Transform parent)
        {
            Root = Object.Instantiate(entry.model, parent, false).transform;
            Height = entry.height;
            rawColor = entry.color;
            top = FindRenderer("TintTop");
            bottom = FindRenderer("TintBottom");
            fill = Root.Find("Fill");
            bunBase = Root.Find("Base");
            bunLid = Root.Find("Lid");
            Paint(top, rawColor);
            Paint(bottom, rawColor);
            if (bunLid != null) bunLid.localPosition = Vector3.up * Height;
        }

        /// <summary>In a burger the first bun is the base and every other one is a lid.</summary>
        public void ShowAsLayer(bool isFirst)
        {
            if (bunLid == null) return;
            bunBase.gameObject.SetActive(isFirst);
            bunLid.gameObject.SetActive(!isFirst);
            bunLid.localPosition = Vector3.zero;
        }

        public void ShowWhole()
        {
            if (bunLid == null) return;
            bunBase.gameObject.SetActive(true);
            bunLid.gameObject.SetActive(true);
            bunLid.localPosition = Vector3.up * Height;
        }

        public void ShowCooked()
        {
            Color cooked = DonenessColors.Get(Doneness.Perfect, rawColor);
            Paint(top, cooked);
            Paint(bottom, cooked);
        }

        public void BlendTowards(Doneness topSide, Doneness bottomSide, float deltaSeconds)
        {
            Blend(top, topSide, deltaSeconds);
            Blend(bottom, bottomSide, deltaSeconds);
        }

        public void SetFill(float amount)
        {
            const float emptyScale = 0.02f;
            if (fill != null) fill.localScale = new Vector3(1, Mathf.Lerp(emptyScale, 1, amount), 1);
        }

        private Renderer FindRenderer(string partName)
        {
            Transform part = Root.Find(partName);
            return part != null ? part.GetComponent<Renderer>() : null;
        }

        private void Blend(Renderer side, Doneness doneness, float deltaSeconds)
        {
            if (side == null) return;
            Color target = DonenessColors.Get(doneness, rawColor);
            side.material.color = Color.Lerp(side.material.color, target, ColorBlendSpeed * deltaSeconds);
        }

        private static void Paint(Renderer side, Color color)
        {
            if (side != null) side.material.color = color;
        }
    }
}
