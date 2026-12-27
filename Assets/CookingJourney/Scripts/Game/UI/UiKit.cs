using System;
using System.Globalization;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Small building blocks that the windows share.</summary>
    public static class UiKit
    {
        public static Label Text(string text, string className = null)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            if (className != null) label.AddToClassList(className);
            return label;
        }

        public static string Stars(double stars) => stars.ToString("0.0", CultureInfo.InvariantCulture);

        public static VisualElement Box(string className, params VisualElement[] children)
        {
            var box = new VisualElement();
            box.AddToClassList(className);
            foreach (VisualElement child in children) box.Add(child);
            return box;
        }

        public static VisualElement Row(string name, string value, string className = null) =>
            Box("row", Text(name, className), Text(value, className));

        /// <param name="amount">From 0 to 1.</param>
        public static VisualElement Bar(double amount)
        {
            VisualElement fill = Box("bar__fill");
            fill.style.width = Length.Percent((float)(amount * 100));
            return Box("bar", fill);
        }

        public static Button Button(string text, Action clicked, bool isEnabled = true)
        {
            var button = new Button(clicked) { text = text };
            button.SetEnabled(isEnabled);
            return button;
        }

        public static Button Choice(string text, bool isOn, Action clicked, bool isEnabled = true)
        {
            Button button = Button(text, clicked, isEnabled);
            button.AddToClassList("choice");
            button.EnableInClassList("choice--on", isOn);
            return button;
        }

        /// <summary>Asks once more before something that cannot be undone.</summary>
        public static void Confirm(this Button button, string question, Action confirmed)
        {
            string label = button.text;
            button.clicked += () =>
            {
                if (button.text == question) confirmed();
                else button.text = question;
            };
            button.RegisterCallback<PointerLeaveEvent>(_ => button.text = label);
        }
    }
}
