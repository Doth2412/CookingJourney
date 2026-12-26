using System;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The end of the game, with what the player did along the way.</summary>
    public sealed class CreditsScreen : GameScreen
    {
        private readonly GameSession session;

        public CreditsScreen(VisualElement root, GameSession session, Action restart) : base(root)
        {
            this.session = session;
            Root.Q<Button>("credits-stay").clicked += Close;
            Root.Q<Button>("credits-keep").clicked += () =>
            {
                Close();
                session.Campaign.KeepRecipe();
            };
            Root.Q<Button>("credits-restart").clicked += restart;
            Root.Q<Button>("credits-quit").clicked += Application.Quit;
        }

        protected override void OnOpening()
        {
            Records records = session.Records;
            Root.Q<Label>("credits-stats").text =
                $"{session.Day.Day - 1} ngày đứng bếp\n{records.Served:N0} món đã bán\n{records.Perfect:N0} món hoàn hảo\n" +
                $"{MoneyFormat.Format(records.Earned)} đã kiếm được\n\n1 cái burger đáng nhớ";
        }
    }
}
