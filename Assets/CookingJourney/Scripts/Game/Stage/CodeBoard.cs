using System.Linq;
using System.Text;
using CookingJourney.Core;
using UnityEngine;

namespace CookingJourney.Game
{
    /// <summary>The wall chart that translates robot orders.</summary>
    public sealed class CodeBoard : MonoBehaviour
    {
        [SerializeField] private TextMesh text;

        private GameSession session;

        public void Construct(GameSession gameSession)
        {
            session = gameSession;
            session.Menu.Changed += Show;
            session.Shop.StatsChanged += Show;
            Show();
        }

        /// <summary>The epilogue takes this board away while the session goes on.</summary>
        private void OnDestroy()
        {
            if (session == null) return;
            session.Menu.Changed -= Show;
            session.Shop.StatsChanged -= Show;
        }

        /// <summary>A short code that always means the same dish.</summary>
        public static string CodeOf(Recipe recipe)
        {
            int sum = recipe.Id.Aggregate(7, (total, letter) => (total * 31 + letter) % 9973);
            return $"{(char)('A' + sum % 26)}{sum % 90 + 10}";
        }

        private void Show()
        {
            var lines = new StringBuilder("ROBOT GỌI MÓN\n");
            foreach (Recipe recipe in session.Menu.Selected) lines.AppendLine($"{CodeOf(recipe)}   {recipe.Name}");
            text.text = lines.ToString();
        }
    }
}
