using System;
using System.Collections.Generic;
using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Shows letters one after another.</summary>
    public sealed class LetterScreen : GameScreen
    {
        private readonly Queue<(Letter letter, Action whenRead)> waiting = new Queue<(Letter, Action)>();
        private readonly Action rustle;
        private Action whenCurrentIsRead;

        public LetterScreen(VisualElement root, Action rustle) : base(root)
        {
            this.rustle = rustle;
            Root.Q<Button>("letter-close").clicked += Close;
            Toggled += ShowNext;
        }

        public void Deliver(Letter letter, Action whenRead = null)
        {
            waiting.Enqueue((letter, whenRead));
            ShowNext();
        }

        private void ShowNext()
        {
            if (IsOpen) return;
            Action whenRead = whenCurrentIsRead;
            whenCurrentIsRead = null;
            whenRead?.Invoke();
            if (IsOpen || waiting.Count == 0) return;

            Letter letter;
            (letter, whenCurrentIsRead) = waiting.Dequeue();
            Root.Q<Label>("letter-from").text = letter.From;
            Root.Q<Label>("letter-body").text = letter.Body;
            rustle();
            Open();
        }
    }
}
