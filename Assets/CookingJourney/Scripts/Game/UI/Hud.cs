using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Everything drawn on top of the kitchen while playing.</summary>
    public sealed class Hud
    {
        private const long PopupMilliseconds = 1200;

        private readonly GameSession session;
        private readonly PlayerInteractor interactor;
        private readonly Camera camera;
        private readonly OrderDisplay orders;
        private readonly VisualElement popups;
        private readonly VisualElement crosshair;
        private readonly Label money;
        private readonly Label debt;
        private readonly Label streak;
        private readonly Label clock;
        private readonly Label objective;
        private readonly Label prompt;

        public Hud(VisualElement root, GameServices services, CustomerLine line, PlayerInteractor interactor, Camera camera)
        {
            session = services.Session;
            this.interactor = interactor;
            this.camera = camera;
            orders = new OrderDisplay(root, line, services.Food, camera);
            popups = root.Q("popups");
            crosshair = root.Q("crosshair");
            money = root.Q<Label>("money");
            debt = root.Q<Label>("debt");
            streak = root.Q<Label>("streak");
            clock = root.Q<Label>("clock");
            objective = root.Q<Label>("objective");
            prompt = root.Q<Label>("prompt");
            line.Served += ShowEarnings;
        }

        public void Refresh()
        {
            money.text = MoneyFormat.Format(session.Wallet.Balance);
            debt.text = session.Debt.IsPaid ? "Hết nợ!" : $"Nợ {MoneyFormat.Format(session.Debt.Remaining)}";
            prompt.text = interactor.Prompt ?? "";
            crosshair.EnableInClassList("active", interactor.Prompt != null);
            RefreshDay(session.Day);
            orders.Refresh();
        }

        private void RefreshDay(DayCycle day)
        {
            bool isServing = day.Phase == DayPhase.Service;
            int streakCount = isServing ? day.Shift.Streak.Count : 0;
            streak.text = streakCount > 1 ? $"Hoàn hảo x{streakCount}  (+{day.Shift.Streak.Bonus:P0})" : "";
            clock.text = isServing ? FormatTime(day.Shift.SecondsLeft) : $"Ngày {day.Day}";
            objective.text = DescribeObjective(day);
        }

        private static string DescribeObjective(DayCycle day)
        {
            switch (day.Phase)
            {
                case DayPhase.Management: return "Mua sắm ở máy tính, rồi lật bảng MỞ CỬA";
                case DayPhase.Prep: return "Sơ chế thoải mái. Rung chuông khi sẵn sàng";
                default: return day.Shift.IsAcceptingCustomers ? "" : "Hết giờ nhận khách, phục vụ nốt!";
            }
        }

        private static string FormatTime(float seconds)
        {
            int whole = Mathf.CeilToInt(seconds);
            return $"{whole / 60}:{whole % 60:00}";
        }

        private void ShowEarnings(CustomerAvatar customer, Sale sale, FoodGrade grade)
        {
            string praise = grade == FoodGrade.Perfect ? "Hoàn hảo! " : "";
            var popup = new Label($"{praise}+{MoneyFormat.Format(sale.Total)}") { pickingMode = PickingMode.Ignore };
            popup.AddToClassList("popup");
            popup.AddToClassList("hud-shadow");
            Vector2 start = RuntimePanelUtils.CameraTransformWorldToPanel(popups.panel, customer.BubblePosition, camera);
            popup.style.left = start.x;
            popups.Add(popup);
            popup.experimental.animation.Start(0f, 1f, (int)PopupMilliseconds, (element, progress) =>
            {
                element.style.top = start.y - 90 * progress;
                element.style.opacity = 1 - progress * progress;
            }).OnCompleted(popup.RemoveFromHierarchy);
        }
    }
}
