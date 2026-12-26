using System;
using System.Linq;
using CookingJourney.Core;
using NUnit.Framework;

public class SessionTests
{
    private static GameSession NewSession(double money = 15, int seed = 1)
    {
        GameContent content = ActOneContent.Create();
        SaveData save = content.NewGame();
        save.Money = money;
        return new GameSession(content, save, new Random(seed));
    }

    private static Dish PerfectDish(Recipe recipe) =>
        new Dish(recipe.IngredientIds.Select(id => new FoodPortion(id, FoodGrade.Perfect)));

    /// <summary>Serves each order once it has waited for the given time.</summary>
    private static void PlayDay(GameSession session, float serveAfterPatience)
    {
        session.Day.OpenKitchen();
        session.Day.StartService();
        while (session.Day.Phase == DayPhase.Service)
        {
            foreach (CustomerOrder order in session.Day.Shift.Orders.ToArray())
            {
                if (order.PatienceLeft > serveAfterPatience) continue;
                foreach (string id in order.Recipe.IngredientIds) session.Pantry.Take(id, 1);
                session.Day.Shift.TryServe(order, PerfectDish(order.Recipe));
            }
            session.Day.Tick(0.1f);
        }
    }

    [Test]
    public void A_good_day_earns_money_and_moves_to_the_next()
    {
        GameSession session = NewSession();
        PlayDay(session, 0.8f);
        Assert.AreEqual(2, session.Day.Day);
        Assert.AreEqual(DayPhase.Management, session.Day.Phase);
        Assert.AreEqual(9, session.Day.Yesterday.Served);
        Assert.Greater(session.Wallet.Balance, 40);
    }

    [Test]
    public void Ignored_customers_leave_and_the_game_goes_on()
    {
        GameSession session = NewSession(money: 0);
        PlayDay(session, -1);
        Assert.AreEqual(0, session.Day.Yesterday.Served);
        Assert.AreEqual(9, session.Day.Yesterday.Lost);
        Assert.AreEqual(805, session.Debt.Remaining, 1e-6);
        PlayDay(session, 0.8f);
        Assert.AreEqual(3, session.Day.Day);
    }

    [Test]
    public void Mr_Bay_comes_every_day_and_pays_five()
    {
        GameSession session = NewSession(money: 100000);
        foreach (Upgrade upgrade in session.Content.Upgrades) Assert.IsTrue(session.Shop.TryBuy(upgrade));
        double paid = -1;
        int visits = 0;
        session.Day.OpenKitchen();
        session.Day.StartService();
        session.Day.Shift.OrderServed += (order, sale, grade) =>
        {
            if (order.Customer.Id != "mr-bay") return;
            visits++;
            paid = sale.Total;
        };
        while (session.Day.Phase == DayPhase.Service)
        {
            foreach (CustomerOrder order in session.Day.Shift.Orders.ToArray())
                session.Day.Shift.TryServe(order, PerfectDish(order.Recipe));
            session.Day.Tick(0.1f);
        }
        Assert.AreEqual(1, visits);
        Assert.AreEqual(5, paid, 1e-6);
    }

    [Test]
    public void Wrong_dish_is_handed_back()
    {
        GameSession session = NewSession();
        session.Day.OpenKitchen();
        session.Day.StartService();
        while (!session.Day.Shift.Orders.Any()) session.Day.Tick(0.1f);
        CustomerOrder order = session.Day.Shift.Orders.First();
        Assert.IsFalse(session.Day.Shift.TryServe(order, PerfectDish(session.Menu.Find("soda"))));
        Assert.Contains(order, session.Day.Shift.Orders.ToArray());
    }

    [Test]
    public void Upgrades_are_bought_in_order_and_unlock_dishes()
    {
        GameSession session = NewSession(money: 1000);
        Upgrade[] menu = session.Shop.InBranch(UpgradeBranch.Menu).ToArray();
        Assert.IsFalse(session.Shop.TryBuy(menu[1]), "cannot skip a level");
        Assert.IsTrue(session.Shop.TryBuy(menu[0]));
        Assert.IsTrue(session.Menu.IsSelected(session.Menu.Find("cheeseburger")), "a new dish goes on sale at once");
        Assert.IsFalse(session.Menu.TryToggle(session.Menu.Find("garden")), "still locked");
    }

    [Test]
    public void New_dishes_never_push_others_off_a_full_menu()
    {
        GameSession session = NewSession(money: 1000);
        Recipe cheeseburger = session.Menu.Find("cheeseburger");
        session.Shop.TryBuy(session.Shop.NextIn(UpgradeBranch.Menu));
        session.Shop.TryBuy(session.Shop.NextIn(UpgradeBranch.Menu));
        Assert.IsTrue(session.Menu.IsSelected(cheeseburger));
        Assert.IsFalse(session.Menu.IsSelected(session.Menu.Find("garden")));

        session.Menu.TryToggle(cheeseburger);
        session.Shop.TryBuy(session.Shop.NextIn(UpgradeBranch.Menu));
        Assert.IsFalse(session.Menu.IsSelected(cheeseburger), "a dish the player removed stays off");
    }

    [Test]
    public void Restock_covers_the_expected_customers()
    {
        GameSession session = NewSession(money: 500);
        Assert.IsTrue(session.Pantry.TryBuy(session.Day.RestockPlan, 1));
        Assert.GreaterOrEqual(session.Pantry.Count("patty"), session.Day.ExpectedCustomers);
        Assert.IsEmpty(session.Day.RestockPlan);
    }

    [Test]
    public void Save_round_trip_keeps_the_restaurant()
    {
        GameSession session = NewSession(money: 1000);
        session.Shop.TryBuy(session.Shop.NextIn(UpgradeBranch.Menu));
        session.Menu.SetTier(3);
        var loaded = new GameSession(session.Content, session.Capture(), new Random(1));
        Assert.AreEqual(session.Wallet.Balance, loaded.Wallet.Balance, 1e-6);
        Assert.AreEqual(2, loaded.Menu.Selected.Count);
        Assert.AreEqual(3, loaded.Menu.TierIndex);
        Assert.AreEqual(session.Shop.Stats.ValueFactor, loaded.Shop.Stats.ValueFactor, 1e-6);
    }

    [Test]
    public void A_decent_player_finishes_act_one_in_a_reasonable_time()
    {
        GameSession session = NewSession();
        while (!session.Debt.IsPaid && session.Day.Day < 60)
        {
            session.Pantry.TryBuy(session.Day.RestockPlan, session.Day.Forecast.IngredientCostFactor);
            if (session.Wallet.Balance >= session.Debt.Remaining) { session.Debt.Pay(); break; }
            foreach (UpgradeBranch branch in Enum.GetValues(typeof(UpgradeBranch)))
            {
                Upgrade next = session.Shop.NextIn(branch);
                if (next != null) session.Shop.TryBuy(next);
            }
            PlayDay(session, 0.6f);
        }
        TestContext.WriteLine($"Act one took {session.Day.Day} days");
        Assert.IsTrue(session.Debt.IsPaid);
        Assert.That(session.Day.Day, Is.InRange(6, 16));
    }
}
