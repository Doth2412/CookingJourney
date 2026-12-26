using System.Collections.Generic;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The small fans that jump around a celebrity.</summary>
    public sealed class FanCrowd
    {
        private readonly List<Transform> fans = new List<Transform>();

        public FanCrowd(GameObject model, Transform star, int count)
        {
            for (int i = 0; i < count; i++) fans.Add(CreateFan(model, star, i, count));
        }

        /// <summary>Takes one fan out of the scene and says where it was.</summary>
        public Vector3 RemoveLast()
        {
            Transform fan = fans[fans.Count - 1];
            fans.RemoveAt(fans.Count - 1);
            Object.Destroy(fan.gameObject);
            return fan.position;
        }

        public void Jump()
        {
            for (int i = 0; i < fans.Count; i++)
            {
                Vector3 position = fans[i].localPosition;
                position.y = Mathf.Abs(Mathf.Sin(Time.time * 7 + i * 1.7f)) * 0.22f;
                fans[i].localPosition = position;
            }
        }

        private static Transform CreateFan(GameObject model, Transform star, int index, int count)
        {
            Transform fan = Object.Instantiate(model, star, false).transform;
            float angle = Mathf.Lerp(-75, 75, count > 1 ? (float)index / (count - 1) : 0.5f);
            fan.localPosition = Quaternion.Euler(0, angle, 0) * Vector3.forward * 0.72f;
            fan.localRotation = Quaternion.Euler(0, angle, 0);
            fan.Find("Body").GetComponent<Renderer>().material.color = Color.HSVToRGB((float)index / count, 0.45f, 1);
            return fan;
        }
    }
}
