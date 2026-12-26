using System;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Decides which window is open. While one is, time stops and the player has no control.</summary>
    public sealed class ScreenManager
    {
        private readonly VisualElement hud;
        private readonly PlayerController player;
        private readonly TitleScreen title;
        private readonly ManagementScreen management;
        private readonly LetterScreen letter;
        private readonly PauseScreen pause;
        private readonly EndingScreen ending;
        private readonly CreditsScreen credits;
        private readonly GameScreen[] all;

        public ScreenManager(VisualElement root, GameServices services, IconSet icons, PlayerController player, GameSettings settings,
            bool isNewGame, Action restart, Action toTitle)
        {
            GameSession session = services.Session;
            this.player = player;
            hud = root.Q("hud");
            pause = new PauseScreen(root.Q("pause"), settings, restart, toTitle);
            title = new TitleScreen(root.Q("title"), session, isNewGame, pause.OpenAsSettings, restart);
            management = new ManagementScreen(root.Q("management"), session, icons);
            letter = new LetterScreen(root.Q("letter"), () => services.Audio.Play(Sound.Paper, player.transform.position));
            ending = new EndingScreen(root.Q("ending"), session.Campaign);
            credits = new CreditsScreen(root.Q("credits"), session, restart);
            all = new GameScreen[] { title, management, letter, ending, credits, pause };
            foreach (GameScreen screen in all) screen.Toggled += ApplyFocus;
            ApplyFocus();
        }

        public void OpenTitle(Action whenLeft)
        {
            title.Toggled += () =>
            {
                if (!title.IsOpen) whenLeft();
            };
            title.Open();
        }

        public void OpenManagement() => management.Open();
        public void CloseManagement() => management.Close();
        public void OpenEnding() => ending.Open();
        public void OpenCredits() => credits.Open();
        public void Deliver(Letter newLetter, Action whenRead = null) => letter.Deliver(newLetter, whenRead);

        /// <summary>Escape closes the top window, or pauses when none is open.</summary>
        public void HandleCancel()
        {
            GameScreen top = all.LastOrDefault(screen => screen.IsOpen);
            if (top == null) pause.OpenWhilePlaying();
            else if (top.CanCancel) top.Close();
        }

        private void ApplyFocus()
        {
            bool isPlaying = !all.Any(screen => screen.IsOpen);
            player.HasControl = isPlaying;
            Time.timeScale = isPlaying ? 1 : 0;
            hud.EnableInClassList("hidden", !isPlaying);
        }
    }
}
