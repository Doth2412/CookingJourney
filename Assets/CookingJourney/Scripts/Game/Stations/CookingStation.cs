using System;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>A group of slots, such as a griddle. Upgrades add slots and widen the flip.</summary>
    public sealed class CookingStation : MonoBehaviour
    {
        [SerializeField] private CookingSlot[] slots;

        public int FlipWidth { get; set; } = 1;

        private void Awake()
        {
            foreach (CookingSlot slot in slots) slot.AssignTo(this);
        }

        public void SetSlotCount(int count)
        {
            for (int i = 0; i < slots.Length; i++) slots[i].gameObject.SetActive(i < count);
        }

        /// <summary>Flips the chosen slot and its neighbours that still need it.</summary>
        public void FlipFrom(CookingSlot first)
        {
            first.Flip();
            int start = Array.IndexOf(slots, first);
            for (int i = 1, flipped = 1; i < slots.Length && flipped < FlipWidth; i++)
            {
                CookingSlot slot = slots[(start + i) % slots.Length];
                if (slot.Item == null || slot.Item.Cooking.IsReady || !slot.Item.Cooking.CanFlip) continue;
                slot.Flip();
                flipped++;
            }
        }
    }
}
