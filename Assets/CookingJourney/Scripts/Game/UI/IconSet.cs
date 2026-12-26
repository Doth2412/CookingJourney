using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The pictures that ArtSource/icons.py rendered, found by what they show.</summary>
    public sealed class IconSet : ScriptableObject
    {
        [SerializeField] private Texture2D[] icons;

        private Dictionary<string, Texture2D> byName;

        public Texture2D Food(string ingredientId) => Find($"food_{ingredientId}");
        public Texture2D Dish(Recipe recipe) => Find($"dish_{recipe.Id}");

        /// <summary>The dish with its layers pulled apart.</summary>
        public Texture2D Order(Recipe recipe) => Find($"order_{recipe.Id}");
        public Texture2D Tool(ToolKind tool) => Find($"tool_{tool}");
        public Texture2D Branch(UpgradeBranch branch) => Find($"branch_{branch}");

        /// <summary>A picture that the mouse does not notice. Without a texture, the class brings its own.</summary>
        public static VisualElement Picture(Texture2D texture, string className)
        {
            var picture = new VisualElement { pickingMode = PickingMode.Ignore };
            picture.AddToClassList(className);
            if (texture != null) picture.style.backgroundImage = texture;
            return picture;
        }

        private Texture2D Find(string iconName)
        {
            byName ??= icons.ToDictionary(icon => icon.name);
            return byName[iconName.Replace('-', '_')];
        }
    }
}
