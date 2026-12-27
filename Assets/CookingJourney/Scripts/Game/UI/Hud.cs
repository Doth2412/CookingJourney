using System.Linq;
using CookingJourney.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Game
{
    /// <summary>Everything drawn on top of the kitchen while playing.</summary>
    public sealed class Hud
    {
        private const float TextSeconds = 0.1f;
        private const int PopupMilliseconds = 1200;
        private const long SubtitleMilliseconds = 5000;
        private const long BumpMilliseconds = 150;
        private const long FlashMilliseconds = 700;
        private const string RegularId = "mr-bay";

        private readonly GameSession session;
        private readonly PlayerInteractor interactor;
        private readonly Camera camera;
        private readonly GameSettings settings;
        private readonly FrameRateMeter frameRate = new FrameRateMeter();
        private readonly OrderDisplay orders;
        private readonly VisualElement popups;
        private readonly VisualElement crosshair;
        private readonly VisualElement seasoning;
        private readonly VisualElement seasoningFill;
        private readonly Label money;
        private readonly Label debt;
        private readonly Label rating;
        private readonly Label streak;
        private readonly Label clock;
        private readonly Label objective;
        private readonly Label prompt;
        private readonly VisualElement debtBar;
        private readonly VisualElement debtFill;
        private readonly VisualElement streakBadge;
        private readonly ToolBar tools;
        private readonly Label fps;
        private readonly Label subtitle;
        private IVisualElementScheduledItem subtitleEnd;
        private IVisualElementScheduledItem ratingFlashEnd;
        private float nextTextTime;
        private int shownStreak;
        private double shownStars;

        public Hud(VisualElement root, GameServices services, IconSet icons, CustomerLine line, PlayerInteractor interactor,
            Camera camera, GameSettings settings)
        {
            session = services.Session;
            this.interactor = interactor;
            this.camera = camera;
            this.settings = settings;
            orders = new OrderDisplay(root, line, icons, camera);
            popups = root.Q("popups");
            crosshair = root.Q("crosshair");
            seasoning = root.Q("seasoning");
            seasoningFill = root.Q("seasoning-fill");
            money = root.Q<Label>("money");
            debt = root.Q<Label>("debt");
            rating = root.Q<Label>("rating");
            streak = root.Q<Label>("streak");
            clock = root.Q<Label>("clock");
            objective = root.Q<Label>("objective");
            prompt = root.Q<Label>("prompt");
            debtBar = root.Q("debt-bar");
            debtFill = root.Q("debt-fill");
            streakBadge = root.Q("streak-badge");
            tools = new ToolBar(root.Q("tools"), interactor, icons);
            fps = root.Q<Label>("fps");
            subtitle = root.Q<Label>("subtitle");
            line.Served += OnServed;
            line.PricesRefused += head => ShowPopup("Đắt quá!", head, "popup--complaint");
            shownStars = session.Reputation.Stars;
            session.Reputation.Changed += FlashRating;
            streakBadge.visible = false;
            Write(subtitle, "");
        }

        public void Refresh()
        {
            frameRate.Tick(Time.unscaledDeltaTime);
            Write(prompt, interactor.Prompt ?? "");
            crosshair.EnableInClassList("active", interactor.Prompt != null);
            seasoning.visible = interactor.SeasonProgress > 0;
            seasoningFill.style.width = Length.Percent(interactor.SeasonProgress * 100);
            orders.Refresh();
            RefreshTexts();
        }

        /// <summary>Nobody reads these faster, and building them every frame feeds the garbage collector.</summary>
        private void RefreshTexts()
        {
            if (Time.unscaledTime < nextTextTime) return;
            nextTextTime = Time.unscaledTime + TextSeconds;
            bool hasDebt = !session.Campaign.IsEpilogue;
            money.parent.visible = hasDebt;
            rating.parent.visible = hasDebt;
            debtBar.visible = hasDebt;
            clock.visible = hasDebt;
            money.text = MoneyFormat.Format(session.Wallet.Balance);
            rating.text = UiKit.Stars(session.Reputation.Stars);
            debt.text = $"Nợ {MoneyFormat.Format(session.Debt.Remaining)}";
            debtFill.style.width = Length.Percent((float)session.Campaign.PaidShare * 100);
            tools.Refresh(session.Shop.Stats.CanSeason);
            fps.text = settings.IsFrameRateShown ? frameRate.Text : "";
            RefreshDay(session.Day);
        }

        /// <summary>Green for a good review, red for a bad one.</summary>
        private void FlashRating()
        {
            double stars = session.Reputation.Stars;
            string mood = stars < shownStars ? "rating--down" : "rating--up";
            shownStars = stars;
            rating.parent.RemoveFromClassList("rating--down");
            rating.parent.RemoveFromClassList("rating--up");
            rating.parent.AddToClassList(mood);
            ratingFlashEnd?.Pause();
            ratingFlashEnd = rating.schedule.Execute(() => rating.parent.RemoveFromClassList(mood)).StartingIn(FlashMilliseconds);
        }

        public void ShowSubtitle(string text)
        {
            Write(subtitle, text);
            subtitleEnd?.Pause();
            subtitleEnd = subtitle.schedule.Execute(() => Write(subtitle, "")).StartingIn(SubtitleMilliseconds);
        }

        /// <summary>A label without words also loses its background.</summary>
        private static void Write(Label label, string text)
        {
            label.text = text;
            label.EnableInClassList("empty", text == "");
        }

        private void ShowStreak(ServiceShift shift)
        {
            int count = shift?.Streak.Count ?? 0;
            if (count == shownStreak) return;
            streakBadge.visible = count > 1;
            if (count > 1) streak.text = $"Hoàn hảo x{count}   +{shift.Streak.Bonus:P0}";
            if (count > shownStreak)
            {
                streakBadge.AddToClassList("bump");
                streakBadge.schedule.Execute(() => streakBadge.RemoveFromClassList("bump")).StartingIn(BumpMilliseconds);
            }
            shownStreak = count;
        }

        private void RefreshDay(DayCycle day)
        {
            bool isServing = day.Phase == DayPhase.Service;
            ShowStreak(isServing ? day.Shift : null);
            clock.text = isServing ? FormatTime(day.Shift.SecondsLeft) : $"Ngày {day.Day}";
            Write(objective, session.Campaign.IsEpilogue ? DescribeEpilogue(day) : DescribeObjective(day));
        }

        private static string DescribeEpilogue(DayCycle day)
        {
            switch (day.Phase)
            {
                case DayPhase.Management: return "Lật bảng MỞ CỬA";
                case DayPhase.Prep: return "Rung chuông mời khách vào";
                default: return "Nấu cho Ông Bảy một cái burger. Không cần vội";
            }
        }

        private string DescribeObjective(DayCycle day)
        {
            switch (day.Phase)
            {
                case DayPhase.Management: return "Mua sắm ở máy tính, rồi lật bảng MỞ CỬA";
                case DayPhase.Prep: return $"{session.Campaign.Act.Tutorial}\nRung chuông khi sẵn sàng.";
                default:
                    if (!day.Machines.HasPower) return "Cúp điện! Máy móc nghỉ";
                    return day.Shift.IsAcceptingCustomers ? "" : "Hết giờ rồi, phục vụ nốt khách trong quán!";
            }
        }

        private static string FormatTime(float seconds)
        {
            int whole = Mathf.CeilToInt(seconds);
            return $"{whole / 60}:{whole % 60:00}";
        }

        private void OnServed(CustomerAvatar customer, Sale sale, FoodGrade grade)
        {
            ShowEarnings(customer, sale, grade);
            if (customer.Order.Customer.Id != RegularId || session.Campaign.IsEpilogue) return;
            var lines = session.Campaign.Act.RegularLines;
            ShowSubtitle($"Ông Bảy: \"{lines[(session.Day.Day - session.Campaign.ActStartDay) % lines.Count]}\"");
        }

        private void ShowEarnings(CustomerAvatar customer, Sale sale, FoodGrade grade)
        {
            string praise = grade == FoodGrade.Perfect ? "Hoàn hảo! " : "";
            Label popup = ShowPopup($"{praise}+{MoneyFormat.Format(sale.Total)}", customer.BubblePosition, null);
            popup?.EnableInClassList("popup--perfect", grade == FoodGrade.Perfect);
            popup?.EnableInClassList("popup--machine", customer.Order.IsClaimedByMachine);
        }

        /// <summary>Words that float up and fade. Returns null when the place is behind the camera.</summary>
        private Label ShowPopup(string text, Vector3 position, string className)
        {
            if (camera.WorldToViewportPoint(position).z <= 0) return null;
            var popup = new Label(text) { pickingMode = PickingMode.Ignore };
            popup.AddToClassList("popup");
            if (className != null) popup.AddToClassList(className);
            Vector2 start = RuntimePanelUtils.CameraTransformWorldToPanel(popups.panel, position, camera);
            popup.style.left = start.x;
            popups.Add(popup);
            popup.experimental.animation.Start(0f, 1f, PopupMilliseconds, (element, progress) =>
            {
                element.style.top = start.y - 90 * progress;
                element.style.opacity = 1 - progress * progress;
            }).OnCompleted(popup.RemoveFromHierarchy);
            return popup;
        }
    }
}
