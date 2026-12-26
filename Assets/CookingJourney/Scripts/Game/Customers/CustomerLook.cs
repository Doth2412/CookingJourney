using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>How one kind of customer differs from the basic bean.</summary>
    [Serializable]
    public struct CustomerLook
    {
        public string customerId;
        public Color color;
        public Vector3 scale;
        public Color hatColor;
        public PrimitiveType hatShape;
        public Vector3 hatSize;
    }
}
