using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>One section of the management window. It redraws itself from the session.</summary>
    public abstract class ManagementPanel
    {
        private readonly VisualElement root;
        private readonly string title;

        protected GameSession Session { get; }

        protected ManagementPanel(VisualElement root, GameSession session, string title)
        {
            this.root = root;
            this.title = title;
            Session = session;
        }

        public void Refresh()
        {
            root.Clear();
            root.Add(UiKit.Text(title, "section__title"));
            Draw(root);
        }

        protected abstract void Draw(VisualElement parent);
    }

    public static class UiKit
    {
        public static Label Text(string text, string className = null)
        {
            var label = new Label(text);
            if (className != null) label.AddToClassList(className);
            return label;
        }

        public static VisualElement Row(string name, string value, string className = null)
        {
            var row = new VisualElement();
            row.AddToClassList("row");
            row.Add(Text(name, className));
            row.Add(Text(value, className));
            return row;
        }

        /// <summary>Lays its children out in two columns.</summary>
        public static VisualElement Grid()
        {
            var grid = new VisualElement();
            grid.AddToClassList("grid");
            return grid;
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
    }

    public sealed class LedgerPanel : ManagementPanel
    {
        public LedgerPanel(VisualElement root, GameSession session) : base(root, session, "Sổ hôm qua") { }

        protected override void Draw(VisualElement parent)
        {
            DayLedger ledger = Session.Day.Yesterday;
            if (ledger == null)
            {
                parent.Add(UiKit.Text("Chưa có gì để ghi.", "muted"));
                return;
            }
            parent.Add(UiKit.Row($"Bán {ledger.Served} món ({ledger.Perfect} hoàn hảo)", MoneyFormat.Format(ledger.Revenue)));
            parent.Add(UiKit.Row("Tip", MoneyFormat.Format(ledger.Tips)));
            parent.Add(UiKit.Row("Nguyên liệu", MoneyFormat.Format(-ledger.Ingredients)));
            parent.Add(UiKit.Row(Session.Campaign.Act.BillName, MoneyFormat.Format(-ledger.Bill)));
            parent.Add(UiKit.Row("Lãi", MoneyFormat.Format(ledger.Profit), "total"));
            if (ledger.Lost > 0) parent.Add(UiKit.Text($"{ledger.Lost} khách bỏ về", "muted"));
        }
    }

    public sealed class ForecastPanel : ManagementPanel
    {
        public ForecastPanel(VisualElement root, GameSession session) : base(root, session, "TV nói về hôm nay") { }

        protected override void Draw(VisualElement parent)
        {
            parent.Add(UiKit.Text(Session.Day.Forecast.Headline));
            parent.Add(UiKit.Text(Session.Day.Forecast.Effect, "muted"));
            parent.Add(UiKit.Text($"Dự kiến {Session.Day.ExpectedCustomers} khách", "muted"));
        }
    }

    public sealed class DebtPanel : ManagementPanel
    {
        public DebtPanel(VisualElement root, GameSession session) : base(root, session, "Khoản nợ") { }

        protected override void Draw(VisualElement parent)
        {
            parent.Add(UiKit.Text(Session.Campaign.Creditor, "muted"));
            double payment = Math.Min(Session.Wallet.Balance, Session.Debt.Remaining);
            parent.Add(UiKit.Row("Còn nợ", MoneyFormat.Format(Session.Debt.Remaining), "total"));
            parent.Add(UiKit.Button($"Trả {MoneyFormat.Format(payment)}", () => Session.Debt.Pay(), payment > 0));
            if (Session.Campaign.IsEndless)
                parent.Add(UiKit.Choice("Trả lại công thức, về quầy cũ", false, Session.Campaign.ReturnRecipe));
        }
    }

    public sealed class UpgradePanel : ManagementPanel
    {
        private static readonly (UpgradeBranch branch, string title)[] Branches =
        {
            (UpgradeBranch.Menu, "Menu: món mới, giá cao hơn"),
            (UpgradeBranch.Kitchen, "Bếp: nấu nhanh hơn, máy móc"),
            (UpgradeBranch.Shop, "Quán: đông khách hơn")
        };

        public UpgradePanel(VisualElement root, GameSession session) : base(root, session, "Nâng cấp") { }

        protected override void Draw(VisualElement parent)
        {
            foreach ((UpgradeBranch branch, string title) in Branches)
            {
                Upgrade[] steps = Session.Shop.InBranch(branch).ToArray();
                parent.Add(UiKit.Row(title, $"{steps.Count(Session.Shop.IsOwned)}/{steps.Length}"));
                Upgrade next = Session.Shop.NextIn(branch);
                if (next == null)
                {
                    parent.Add(UiKit.Text("Đã nâng hết.", "muted"));
                    continue;
                }
                parent.Add(UiKit.Button($"{next.Name}: {MoneyFormat.Format(next.Cost)}", () => Session.Shop.TryBuy(next),
                    Session.Shop.CanBuy(next)));
                parent.Add(UiKit.Text(next.Description, "muted"));
            }
        }
    }

    public sealed class MenuPanel : ManagementPanel
    {
        public MenuPanel(VisualElement root, GameSession session) : base(root, session, "Menu và giá") { }

        protected override void Draw(VisualElement parent)
        {
            MenuBoard menu = Session.Menu;
            parent.Add(UiKit.Text($"Chọn tối đa {menu.Slots} món", "muted"));
            VisualElement dishes = UiKit.Grid();
            parent.Add(dishes);
            foreach (Recipe recipe in menu.Unlocked)
                dishes.Add(UiKit.Choice($"{recipe.Name}: {MoneyFormat.Format(menu.PriceOf(recipe))}", menu.IsSelected(recipe),
                    () => menu.TryToggle(recipe)));

            var tiers = new VisualElement();
            tiers.AddToClassList("tiers");
            for (int i = 0; i < menu.Tiers.Count; i++)
            {
                int index = i;
                tiers.Add(UiKit.Choice(menu.Tiers[i].Name, i == menu.TierIndex, () => menu.SetTier(index)));
            }
            parent.Add(tiers);
            parent.Add(UiKit.Text("Giá cao thì ít khách, giá rẻ thì đông.", "muted"));
        }
    }

    public sealed class PantryPanel : ManagementPanel
    {
        public PantryPanel(VisualElement root, GameSession session) : base(root, session, "Nguyên liệu") { }

        protected override void Draw(VisualElement parent)
        {
            double marketFactor = Session.Day.Forecast.IngredientCostFactor;
            VisualElement stock = UiKit.Grid();
            parent.Add(stock);
            foreach (string id in Session.Menu.Selected.SelectMany(recipe => recipe.IngredientIds).Distinct())
                stock.Add(UiKit.Row(Session.Pantry.Find(id).Name, Session.Pantry.Count(id).ToString()));

            IReadOnlyDictionary<string, int> plan = Session.Day.RestockPlan;
            double cost = Session.Pantry.CostOf(plan, marketFactor);
            string text = plan.Count == 0 ? "Đủ dùng cho hôm nay" : $"Đặt đủ: {MoneyFormat.Format(cost)}";
            parent.Add(UiKit.Button(text, () => Session.Pantry.TryBuy(plan, marketFactor),
                plan.Count > 0 && Session.Wallet.CanAfford(cost)));
            string spoilage = Session.Shop.Stats.KeepsFoodFresh ? "Đồ thừa nằm trong tủ đông." : "Đồ thừa hỏng một nửa qua đêm.";
            parent.Add(UiKit.Text($"{spoilage} Thiếu thì giao gấp, giá gấp 3.", "muted"));
        }
    }
}
