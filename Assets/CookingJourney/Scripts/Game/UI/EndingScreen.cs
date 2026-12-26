using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The choice at the end: give the recipe back, or keep it.</summary>
    public sealed class EndingScreen : GameScreen
    {
        public EndingScreen(VisualElement root, Campaign campaign) : base(root)
        {
            Root.Q<Button>("ending-return").clicked += () =>
            {
                Close();
                campaign.ReturnRecipe();
            };
            Root.Q<Button>("ending-keep").clicked += () =>
            {
                Close();
                campaign.KeepRecipe();
            };
        }

        /// <summary>The story cannot go on without an answer.</summary>
        public override bool CanCancel => false;
    }
}
