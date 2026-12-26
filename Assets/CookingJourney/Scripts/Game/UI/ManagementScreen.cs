using CookingJourney.Core;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>The window for everything between two shifts.</summary>
    public sealed class ManagementScreen : GameScreen
    {
        private readonly GameSession session;
        private readonly Label title;
        private readonly ManagementPanel[] panels;

        public ManagementScreen(VisualElement root, GameSession session) : base(root)
        {
            this.session = session;
            title = Root.Q<Label>("management-title");
            panels = new ManagementPanel[]
            {
                new LedgerPanel(Root.Q("ledger"), session),
                new ForecastPanel(Root.Q("forecast"), session),
                new DebtPanel(Root.Q("debt-panel"), session),
                new UpgradePanel(Root.Q("upgrades"), session),
                new MenuPanel(Root.Q("menu"), session),
                new PantryPanel(Root.Q("pantry"), session)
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

        private string DescribeAct() => session.Campaign.IsEndless
            ? $"Vô tận, chủ nợ thứ {session.Campaign.EndlessLevel}"
            : $"Chặng {session.Campaign.ActIndex + 1}: {session.Campaign.Act.Title}";

        private void Refresh()
        {
            title.text = $"{DescribeAct()}   |   Ngày {session.Day.Day}   |   {MoneyFormat.Format(session.Wallet.Balance)}";
            foreach (ManagementPanel panel in panels) panel.Refresh();
        }
    }
}
