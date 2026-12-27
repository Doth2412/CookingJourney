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
            VisualElement profit = UiKit.Row("Lãi", MoneyFormat.Format(ledger.Profit), "total");
            profit[1].AddToClassList(ledger.Profit >= 0 ? "gain" : "loss");
            parent.Add(profit);
            if (ledger.Reviews > 0) parent.Add(UiKit.Row("Khách chấm", $"{UiKit.Stars(ledger.AverageStars)} sao"));
            string[] losses =
            {
                ledger.PutOff > 0 ? $"{ledger.PutOff} chê đắt" : null,
                ledger.Lost > 0 ? $"{ledger.Lost} hết chỗ, đợi lâu" : null
            };
            string lost = string.Join(", ", losses.Where(loss => loss != null));
            if (lost != "") parent.Add(UiKit.Text($"Bỏ về: {lost}", "loss"));
        }
    }

    public sealed class ForecastPanel : ManagementPanel
    {
        public ForecastPanel(VisualElement root, GameSession session) : base(root, session, "TV nói về hôm nay") { }

        protected override void Draw(VisualElement parent)
        {
            parent.Add(UiKit.Text(Session.Day.Forecast.Headline));
            parent.Add(UiKit.Text(Session.Day.Forecast.Effect, "muted"));
            parent.Add(UiKit.Text($"Khoảng {Session.Day.ExpectedCustomers} khách, nấu nhanh thì hơn", "muted"));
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
            parent.Add(UiKit.Bar(Session.Campaign.PaidShare));
            parent.Add(UiKit.Button($"Trả {MoneyFormat.Format(payment)}", () => Session.Debt.Pay(), payment > 0));
            if (Session.Campaign.IsEndless)
                parent.Add(UiKit.Choice("Trả lại công thức, về quầy cũ", false, Session.Campaign.ReturnRecipe));
        }
    }

    /// <summary>The next step of each branch, as a card.</summary>
    public sealed class UpgradePanel : ManagementPanel
    {
        private readonly IconSet icons;

        public UpgradePanel(VisualElement root, GameSession session, IconSet icons) : base(root, session, "Nâng cấp") => this.icons = icons;

        protected override void Draw(VisualElement parent)
        {
            parent.Add(CreateCard(UpgradeBranch.Menu, "Menu: món mới, giá cao hơn"));
            parent.Add(CreateCard(UpgradeBranch.Kitchen, "Bếp: nấu nhanh hơn, máy móc"));
            parent.Add(CreateCard(UpgradeBranch.Shop, "Quán: đông khách hơn"));
        }

        private VisualElement CreateCard(UpgradeBranch branch, string title)
        {
            Upgrade[] steps = Session.Shop.InBranch(branch).ToArray();
            int owned = steps.Count(Session.Shop.IsOwned);
            VisualElement text = UiKit.Box("upgrade__text", UiKit.Row(title, $"{owned}/{steps.Length}", "upgrade__branch"));
            text.Add(UiKit.Bar((double)owned / Math.Max(1, steps.Length)));
            Upgrade next = Session.Shop.NextIn(branch);
            if (next == null) text.Add(UiKit.Text("Đã nâng hết!", "upgrade__name"));
            else
            {
                text.Add(UiKit.Text(next.Name, "upgrade__name"));
                text.Add(UiKit.Text(next.Description, "muted"));
                text.Add(UiKit.Button($"Mua  {MoneyFormat.Format(next.Cost)}", () => Session.Shop.TryBuy(next), Session.Shop.CanBuy(next)));
            }
            return UiKit.Box("upgrade", IconSet.Picture(icons.Branch(branch), "upgrade__icon"), text);
        }
    }

    public sealed class MenuPanel : ManagementPanel
    {
        private readonly IconSet icons;

        public MenuPanel(VisualElement root, GameSession session, IconSet icons) : base(root, session, "Menu và giá") => this.icons = icons;

        protected override void Draw(VisualElement parent)
        {
            MenuBoard menu = Session.Menu;
            Label details = UiKit.Text($"Đang bán {menu.Selected.Count}/{menu.Slots} món. Bấm để đổi.", "muted");
            parent.Add(details);
            VisualElement tiles = UiKit.Box("tiles");
            foreach (Recipe recipe in menu.Unlocked) tiles.Add(CreateTile(recipe, details));
            parent.Add(tiles);

            VisualElement tiers = UiKit.Box("tiers");
            for (int i = 0; i < menu.Tiers.Count; i++)
            {
                int index = i;
                tiers.Add(UiKit.Choice(menu.Tiers[i].Name, i == menu.TierIndex, () => menu.SetTier(index)));
            }
            parent.Add(tiers);
            parent.Add(UiKit.Text(DescribePrices(), "muted"));
        }

        private string DescribePrices()
        {
            double walkOut = Session.Day.WalkOutChance;
            string complaints = walkOut > 0 ? $"Cứ 100 khách thì {walkOut * 100:0} người chê đắt, bỏ về." : "Không ai chê đắt.";
            return $"{complaints} Bị chê thì tụt sao. Ít sao thì vắng khách và khách khó tính hơn.";
        }

        /// <summary>The name shows up in the line above while the mouse is on the dish.</summary>
        private Button CreateTile(Recipe recipe, Label details)
        {
            MenuBoard menu = Session.Menu;
            Button tile = UiKit.Choice("", menu.IsSelected(recipe), () => menu.TryToggle(recipe));
            tile.AddToClassList("dish");
            tile.Add(IconSet.Picture(icons.Dish(recipe), "dish__icon"));
            tile.Add(UiKit.Text(MoneyFormat.Format(menu.PriceOf(recipe)), "dish__price"));
            string usual = details.text;
            tile.RegisterCallback<PointerEnterEvent>(_ => details.text = recipe.Name);
            tile.RegisterCallback<PointerLeaveEvent>(_ => details.text = usual);
            return tile;
        }
    }

    public sealed class PantryPanel : ManagementPanel
    {
        private readonly IconSet icons;

        public PantryPanel(VisualElement root, GameSession session, IconSet icons) : base(root, session, "Nguyên liệu") => this.icons = icons;

        protected override void Draw(VisualElement parent)
        {
            double marketFactor = Session.Day.Forecast.IngredientCostFactor;
            VisualElement stock = UiKit.Box("tiles");
            foreach (string id in Session.Menu.Selected.SelectMany(recipe => recipe.IngredientIds).Distinct())
                stock.Add(UiKit.Box("stock", IconSet.Picture(icons.Food(id), "stock__icon"), UiKit.Text(Session.Pantry.Count(id).ToString())));
            parent.Add(stock);

            IReadOnlyDictionary<string, int> plan = Session.Day.RestockPlan;
            double cost = Session.Pantry.CostOf(plan, marketFactor);
            string text = plan.Count == 0 ? "Đủ dùng cho hôm nay" : $"Đặt đủ:  {MoneyFormat.Format(cost)}";
            parent.Add(UiKit.Button(text, () => Session.Pantry.TryBuy(plan, marketFactor),
                plan.Count > 0 && Session.Wallet.CanAfford(cost)));
            string spoilage = Session.Shop.Stats.KeepsFoodFresh ? "Đồ thừa nằm trong tủ đông." : "Đồ thừa hỏng một nửa qua đêm.";
            parent.Add(UiKit.Text($"{spoilage} Thiếu thì giao gấp, giá gấp 3.", "muted"));
        }
    }
}
