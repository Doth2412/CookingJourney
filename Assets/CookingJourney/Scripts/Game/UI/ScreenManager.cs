using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Decides which window is open. While one is, time stops and the player has no control.</summary>
    public sealed class ScreenManager
    {
        private readonly PlayerController player;
        private readonly Queue<Letter> letters = new Queue<Letter>();
        private readonly ManagementScreen management;
        private readonly LetterScreen letter;
        private readonly PauseScreen pause;
        private readonly GameScreen[] all;

        public ScreenManager(VisualElement root, GameSession session, PlayerController player, Action restart)
        {
            this.player = player;
            management = new ManagementScreen(root.Q("management"), session);
            letter = new LetterScreen(root.Q("letter"));
            pause = new PauseScreen(root.Q("pause"), player, restart);
            all = new GameScreen[] { management, letter, pause };
            foreach (GameScreen screen in all) screen.Toggled += ApplyFocus;
            letter.Toggled += ShowNextLetter;
            ApplyFocus();
        }

        public void OpenManagement() => management.Open();

        public void Deliver(Letter newLetter)
        {
            letters.Enqueue(newLetter);
            ShowNextLetter();
        }

        /// <summary>Escape closes the top window, or pauses when none is open.</summary>
        public void HandleCancel()
        {
            GameScreen top = all.LastOrDefault(screen => screen.IsOpen);
            if (letter.IsOpen) letter.Close();
            else if (top != null) top.Close();
            else pause.Open();
        }

        private void ShowNextLetter()
        {
            if (!letter.IsOpen && letters.Count > 0) letter.Show(letters.Dequeue());
        }

        private void ApplyFocus()
        {
            bool isPlaying = !all.Any(screen => screen.IsOpen);
            player.HasControl = isPlaying;
            Time.timeScale = isPlaying ? 1 : 0;
        }
    }
}
