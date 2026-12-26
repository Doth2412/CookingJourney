using System;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The first thing the player sees, in front of their own restaurant.</summary>
    public sealed class TitleScreen : GameScreen
    {
        public TitleScreen(VisualElement root, GameSession session, bool isNewGame, Action openSettings, Action restart) : base(root)
        {
            var start = Root.Q<Button>("title-continue");
            var newGame = Root.Q<Button>("title-new");
            start.clicked += Close;
            // Without a save there is nothing to continue and nothing to lose.
            if (isNewGame) newGame.clicked += Close;
            else newGame.Confirm("Xóa hết? Bấm lần nữa", restart);
            start.EnableInClassList("hidden", isNewGame);
            Root.Q<Button>("title-settings").clicked += openSettings;
            Root.Q<Button>("title-quit").clicked += Application.Quit;
            Root.Q<Label>("title-progress").text = isNewGame ? "" :
                $"{session.Campaign.Describe()}, ngày {session.Day.Day}, {MoneyFormat.Format(session.Wallet.Balance)}";
        }

        public override bool CanCancel => false;
    }
}
