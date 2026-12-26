using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>Holds one item at a time.</summary>
    public sealed class PlayerHand : MonoBehaviour
    {
        [SerializeField] private Transform anchor;

        public CarriedItem Held { get; private set; }
        public bool IsEmpty => Held == null;

        public void Take(CarriedItem item)
        {
            Debug.Assert(IsEmpty, "The hand already holds something.");
            Held = item;
            item.MoveTo(anchor, Vector3.zero);
        }

        public CarriedItem Release()
        {
            CarriedItem item = Held;
            Held = null;
            return item;
        }

        public void Discard()
        {
            if (!IsEmpty) Destroy(Release().gameObject);
        }
    }
}
