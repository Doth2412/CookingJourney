using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;

/// <summary>A pretend player with limited hands. Used to check the pacing of the whole game.</summary>
public sealed class PlayerBot
{
    /// <summary>Seconds of work per dish cooked by hand in each act. Tools make later acts faster.</summary>
    private static readonly float[] SecondsPerDish = { 13, 8.5f, 5.5f, 3.2f };
    private const float SecondsPerSeasoning = 1.2f;
    private const float TickSeconds = 0.25f;

    private readonly GameSession session;
    private readonly float skill;
    private readonly bool isIdle;

    /// <summary>Which notch of the price dial to use today.</summary>
    public Func<GameSession, int> PickTier { get; set; } = session => session.Menu.TierIndex;

    public PlayerBot(GameSession session, float skill = 1, bool isIdle = false)
    {
        this.session = session;
        this.skill = skill;
        this.isIdle = isIdle;
    }

    public void Manage()
    {
        PickMenu();
        BuyUpgrades();
        PickMenu();
        session.Menu.SetTier(PickTier(session));
        session.Pantry.TryBuy(session.Day.RestockPlan, session.Day.Forecast.IngredientCostFactor);
    }

    public void PlayDay()
    {
        session.Day.OpenKitchen();
        session.Day.StartService();
        float busyFor = 0;
        while (session.Day.Phase == DayPhase.Service)
        {
            busyFor -= TickSeconds;
            if (!isIdle && busyFor <= 0) busyFor += Work();
            busyFor = Math.Max(busyFor, -1);
            session.Day.Tick(TickSeconds);
        }
    }

    /// <summary>Seasons what is about to arrive, otherwise cooks for whoever waits longest. Returns the time spent.</summary>
    private float Work()
    {
        Delivery plain = session.Shop.Stats.CanSeason
            ? session.Day.Machines.Deliveries.FirstOrDefault(delivery => delivery.Dish.CanSeason)
            : null;
        if (plain != null)
        {
            plain.Season();
            bool hasHose = session.Shop.Stats.Tools.Contains(ToolKind.SauceHose);
            return SecondsPerSeasoning / skill * (hasHose ? 0.4f : 1);
        }

        CustomerOrder order = session.Day.Shift.Orders.Where(waiting => !waiting.IsClaimedByMachine)
            .OrderBy(waiting => waiting.PatienceLeft).FirstOrDefault();
        if (order == null) return 0;
        while (order.IsBlocked) order.ChaseOffFan();
        foreach (string id in order.Recipe.IngredientIds) session.Pantry.Take(id, 1);
        session.Day.Shift.TryServe(order, Dish.Of(order.Recipe.IngredientIds, FoodGrade.Perfect));
        return SecondsPerDish[session.Campaign.ActIndex] / skill;
    }

    private void PickMenu()
    {
        List<Recipe> best = session.Menu.Unlocked.OrderByDescending(recipe => recipe.PriceFactor).Take(session.Menu.Slots).ToList();
        foreach (Recipe recipe in best.Where(recipe => !session.Menu.IsSelected(recipe)))
        {
            if (session.Menu.Selected.Count >= session.Menu.Slots)
                session.Menu.TryToggle(session.Menu.Selected.First(selected => !best.Contains(selected)));
            session.Menu.TryToggle(recipe);
        }
    }

    private void BuyUpgrades()
    {
        double budget = session.Debt.Remaining;
        if (session.Wallet.Balance >= budget) session.Debt.Pay();
        while (true)
        {
            Upgrade cheapest = Enum.GetValues(typeof(UpgradeBranch)).Cast<UpgradeBranch>()
                .Select(session.Shop.NextIn).Where(upgrade => upgrade != null).OrderBy(upgrade => upgrade.Cost).FirstOrDefault();
            if (cheapest == null || cheapest.Cost > session.Debt.Remaining || !session.Shop.TryBuy(cheapest)) return;
        }
    }
}
