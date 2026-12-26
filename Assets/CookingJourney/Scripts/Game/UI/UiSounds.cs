using System;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Clicks for every button and option, also the ones that are added later.</summary>
    public static class UiSounds
    {
        public static void Attach(VisualElement root, Action click)
        {
            root.RegisterCallback<ClickEvent>(press =>
            {
                if (press.target is Button || press.target is Toggle || (press.target as VisualElement)?.GetFirstAncestorOfType<Toggle>() != null) click();
            }, TrickleDown.TrickleDown);
        }
    }
}
