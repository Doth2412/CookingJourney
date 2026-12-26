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

        public void Construct(GameSession session)
        {
            session.Menu.Changed += () => Show(session);
            session.Shop.StatsChanged += () => Show(session);
            Show(session);
        }

        /// <summary>A short code that always means the same dish.</summary>
        public static string CodeOf(Recipe recipe)
        {
            int sum = recipe.Id.Aggregate(7, (total, letter) => (total * 31 + letter) % 9973);
            return $"{(char)('A' + sum % 26)}{sum % 90 + 10}";
        }

        private void Show(GameSession session)
        {
            var lines = new StringBuilder("ROBOT GỌI MÓN\n");
            foreach (Recipe recipe in session.Menu.Selected) lines.AppendLine($"{CodeOf(recipe)}   {recipe.Name}");
            text.text = lines.ToString();
        }
    }
}
