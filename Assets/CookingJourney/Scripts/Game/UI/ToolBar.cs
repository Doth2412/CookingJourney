using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>One slot for each tool the player owns. It stays empty until there is something to choose.</summary>
    public sealed class ToolBar
    {
        private readonly VisualElement root;
        private readonly PlayerInteractor interactor;
        private readonly IconSet icons;
        private readonly Dictionary<Tool, VisualElement> slots = new Dictionary<Tool, VisualElement>();
        private bool showsSeasoning;

        public ToolBar(VisualElement root, PlayerInteractor interactor, IconSet icons)
        {
            this.root = root;
            this.interactor = interactor;
            this.icons = icons;
        }

        public void Refresh(bool canSeason)
        {
            Tool[] owned = interactor.OwnedTools.ToArray();
            if (owned.Length != slots.Count || canSeason != showsSeasoning) Rebuild(owned, canSeason);
            foreach (KeyValuePair<Tool, VisualElement> slot in slots) slot.Value.EnableInClassList("tool--on", slot.Key == interactor.Current);
        }

        private void Rebuild(Tool[] owned, bool canSeason)
        {
            showsSeasoning = canSeason;
            slots.Clear();
            root.Clear();
            foreach (Tool tool in owned) slots.Add(tool, CreateSlot(tool));
            if (owned.Length > 1)
                foreach (VisualElement slot in slots.Values) root.Add(slot);
            if (canSeason) root.Add(UiKit.Text("Giữ E: Nêm", "tool-hint"));
        }

        private VisualElement CreateSlot(Tool tool)
        {
            var slot = new VisualElement { pickingMode = PickingMode.Ignore };
            slot.AddToClassList("tool");
            slot.Add(IconSet.Picture(icons.Tool(tool.Kind), "tool__icon"));
            slot.Add(UiKit.Text(((int)tool.Kind + 1).ToString(), "tool__key"));
            return slot;
        }
    }
}
