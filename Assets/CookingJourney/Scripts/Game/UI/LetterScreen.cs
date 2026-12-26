using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    public sealed class LetterScreen : GameScreen
    {
        public LetterScreen(VisualElement root) : base(root) =>
            Root.Q<Button>("letter-close").clicked += Close;

        public void Show(Letter letter)
        {
            Root.Q<Label>("letter-from").text = letter.From;
            Root.Q<Label>("letter-body").text = letter.Body;
            Open();
        }
    }
}
