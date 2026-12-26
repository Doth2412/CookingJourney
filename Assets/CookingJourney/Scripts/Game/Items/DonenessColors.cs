using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    public static class DonenessColors
    {
        public static Color Get(Doneness doneness, Color raw)
        {
            switch (doneness)
            {
                case Doneness.Okay: return new Color(0.66f, 0.4f, 0.28f);
                case Doneness.Perfect: return new Color(0.78f, 0.45f, 0.14f);
                case Doneness.Overdone: return new Color(0.27f, 0.15f, 0.08f);
                case Doneness.Burnt: return new Color(0.05f, 0.05f, 0.05f);
                default: return raw;
            }
        }
    }
}
