using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The window for everything between two shifts.</summary>
    public sealed class ManagementScreen : GameScreen
    {
        private readonly GameSession session;
        private readonly Label title;
        private readonly Label money;
        private readonly Label rating;
        private readonly ManagementPanel[] panels;

        public ManagementScreen(VisualElement root, GameSession session, IconSet icons) : base(root)
        {
            this.session = session;
            title = Root.Q<Label>("management-title");
            money = Root.Q<Label>("management-money");
            rating = Root.Q<Label>("management-rating");
            panels = new ManagementPanel[]
            {
                new LedgerPanel(Root.Q("ledger"), session),
                new ForecastPanel(Root.Q("forecast"), session),
                new DebtPanel(Root.Q("debt-panel"), session),
                new UpgradePanel(Root.Q("upgrades"), session, icons),
                new MenuPanel(Root.Q("menu"), session, icons),
                new PantryPanel(Root.Q("pantry"), session, icons)
            };
            Root.Q<Button>("management-close").clicked += Close;

            session.Wallet.Changed += RefreshIfOpen;
            session.Debt.Changed += RefreshIfOpen;
            session.Shop.StatsChanged += RefreshIfOpen;
            session.Menu.Changed += RefreshIfOpen;
            session.Pantry.Changed += RefreshIfOpen;
        }

        protected override void OnOpening() => Refresh();

        private void RefreshIfOpen()
        {
            if (IsOpen) Refresh();
        }

        private void Refresh()
        {
            title.text = $"{session.Campaign.Describe()}   |   Ngày {session.Day.Day}";
            money.text = MoneyFormat.Format(session.Wallet.Balance);
            rating.text = UiKit.Stars(session.Reputation.Stars);
            foreach (ManagementPanel panel in panels) panel.Refresh();
        }
    }
}
