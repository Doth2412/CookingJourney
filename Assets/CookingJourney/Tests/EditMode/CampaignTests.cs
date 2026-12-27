using System;
using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using NUnit.Framework;

public class CampaignTests
{
    private static GameSession NewSession(int act = 0, double money = 15, int seed = 1, bool ownsEverything = false)
    {
        GameContent content = GameCatalog.Create();
        SaveData save = content.NewGame();
        save.Act = act;
        save.Money = money;
        save.Debt = content.Acts[act].Debt;
        int ownedActs = ownsEverything ? act + 1 : act;
        save.Upgrades = content.Acts.Take(ownedActs).SelectMany(reached => reached.Upgrades).Select(upgrade => upgrade.Id).ToArray();
        return new GameSession(content, save, new Random(seed));
    }

    [TestCase(0.7f, 40, 62)]
    [TestCase(1f, 33, 52)]
    [TestCase(1.4f, 30, 48)]
    public void The_whole_game_can_be_finished(float skill, int minDays, int maxDays)
    {
        GameSession session = NewSession();
        var bot = new PlayerBot(session, skill);
        int actStart = 1;
        var report = new System.Text.StringBuilder();
        void Report(string what)
        {
            DayLedger last = session.Day.Yesterday;
            report.AppendLine($"{what}: {session.Day.Day - actStart} days, last profit {MoneyFormat.Format(last.Profit)}, " +
                $"served {last.Served}, perfect {last.Perfect}, lost {last.Lost}, " +
                $"upgrades {session.Shop.OwnedIds.Count()}");
            actStart = session.Day.Day;
        }
        session.Campaign.ActStarted += act => Report("before " + act.Title);
        while (!session.Campaign.MustChooseEnding && session.Day.Day < 150)
        {
            bot.Manage();
            if (!session.Campaign.MustChooseEnding) bot.PlayDay();
        }
        Report("ending");
        Assert.IsTrue(session.Campaign.MustChooseEnding);
        Assert.That(session.Day.Day, Is.InRange(minDays, maxDays), report.ToString());
    }

    [TestCase(2)]
    [TestCase(3)]
    public void Machines_alone_earn_a_quarter_of_what_a_player_earns(int act)
    {
        double idle = ProfitOf(NewSession(act, 1e12, ownsEverything: true), isIdle: true);
        double active = ProfitOf(NewSession(act, 1e12, ownsEverything: true), isIdle: false);
        TestContext.WriteLine($"idle {idle / active:P0}");
        Assert.That(idle / active, Is.InRange(0.15, 0.4));
    }

    private static double ProfitOf(GameSession session, bool isIdle)
    {
        var bot = new PlayerBot(session, 1, isIdle);
        bot.Manage();
        double total = 0;
        for (int day = 0; day < 3; day++)
        {
            bot.PlayDay();
            total += session.Day.Yesterday.Profit;
        }
        return total;
    }

    [Test]
    public void Paying_the_creditor_starts_the_next_act()
    {
        GameSession session = NewSession(money: 1000);
        double oldPrice = session.Menu.PriceOf(session.Menu.Find("classic"));
        Act started = null;
        session.Campaign.ActStarted += act => started = act;
        Assert.AreEqual(0, session.Campaign.PaidShare, 1e-6);
        session.Debt.Forgive(session.Debt.Remaining / 4);
        Assert.AreEqual(0.25, session.Campaign.PaidShare, 1e-6);
        session.Debt.Pay();
        Assert.AreSame(session.Content.Acts[1], started);
        Assert.AreEqual(session.Content.Acts[1].Debt, session.Debt.Remaining);
        Assert.AreEqual(oldPrice * 10, session.Menu.PriceOf(session.Menu.Find("classic")), 1e-6);
        Assert.IsTrue(session.Shop.Stats.CanSeason && session.Shop.Stats.CanThrow);
        Assert.AreEqual("cheese", session.Shop.NextIn(UpgradeBranch.Menu).Id, "skipped upgrades can still be bought");
    }

    [Test]
    public void Keeping_the_recipe_goes_on_forever()
    {
        GameSession session = NewSession(3, 1e15, ownsEverything: true);
        session.Debt.Pay();
        Assert.IsTrue(session.Campaign.MustChooseEnding);
        session.Campaign.KeepRecipe();
        Assert.IsFalse(session.Campaign.MustChooseEnding);
        double firstDebt = session.Debt.Remaining;
        Upgrade upgrade = session.Shop.NextIn(UpgradeBranch.Menu);
        Assert.IsTrue(session.Shop.TryBuy(upgrade));
        Assert.AreNotEqual(upgrade.Id, session.Shop.NextIn(UpgradeBranch.Menu).Id);
        session.Debt.Pay();
        Assert.Greater(session.Debt.Remaining, firstDebt);
        Assert.AreEqual(2, session.Campaign.EndlessLevel);

        var loaded = new GameSession(session.Content, session.Capture(), new Random(1));
        Assert.IsTrue(loaded.Campaign.IsEndless);
        Assert.AreEqual(session.Shop.Stats.ValueFactor, loaded.Shop.Stats.ValueFactor, 1);
    }

    [Test]
    public void Returning_the_recipe_leaves_one_customer_and_ends_the_game()
    {
        GameSession session = NewSession(3, 1e15, ownsEverything: true);
        session.Debt.Pay();
        session.Campaign.ReturnRecipe();
        Assert.AreEqual(2, session.Shop.Stats.GriddleSlots);
        bool isOver = false;
        session.Campaign.EpilogueFinished += () => isOver = true;
        session.Day.OpenKitchen();
        session.Day.StartService();
        for (int i = 0; i < 4000; i++) session.Day.Tick(0.1f);
        CustomerOrder order = session.Day.Shift.Orders.Single();
        Assert.AreEqual("mr-bay", order.Customer.Id, "he waits as long as it takes");
        Assert.IsTrue(session.Day.Shift.TryServe(order, Dish.Of(order.Recipe.IngredientIds, FoodGrade.Okay)));
        session.Day.Tick(0.1f);
        Assert.IsTrue(isOver);

        session.Campaign.KeepRecipe();
        Assert.IsTrue(session.Campaign.IsEndless, "the player can change their mind");
        Assert.Greater(session.Shop.Stats.GriddleSlots, 2);
    }

    [Test]
    public void The_sauce_saves_okay_food_only()
    {
        Assert.AreEqual(FoodGrade.Perfect, Dish.Of(new[] { "bun" }, FoodGrade.Okay).Season().Grade);
        Assert.AreEqual(FoodGrade.Overdone, Dish.Of(new[] { "bun" }, FoodGrade.Overdone).Season().Grade);
    }

    [Test]
    public void Fussy_guests_are_judged_by_their_own_rules()
    {
        CustomerProfile[] customers = GameCatalog.Create().Acts.SelectMany(act => act.Customers).ToArray();
        Recipe classic = GameCatalog.Create().Recipes.First(recipe => recipe.Id == "classic");
        Dish okay = Dish.Of(classic.IngredientIds, FoodGrade.Okay);
        CustomerOrder OrderOf(string id) => new CustomerOrder(customers.First(customer => customer.Id == id), classic, 1, 0, 1);

        Assert.AreEqual(FoodGrade.Rejected, OrderOf("reviewer").Judge(okay));
        Assert.AreEqual(FoodGrade.Perfect, OrderOf("reviewer").Judge(okay.Season()));
        Assert.AreEqual(FoodGrade.Okay, OrderOf("future-self").Judge(Dish.Of(new[] { "soda" }, FoodGrade.Okay)));
        CustomerOrder celebrity = OrderOf("celebrity");
        while (celebrity.IsBlocked) celebrity.ChaseOffFan();
        Assert.AreEqual(FoodGrade.Okay, celebrity.Judge(okay));
    }

    [Test]
    public void Jammed_machines_stop_until_knocked()
    {
        var recipe = new Recipe("x", "x", 1, "x");
        var machine = new Machine(new MachineSpec("m", "m", 1000), new Random(1));
        machine.Start(new CustomerOrder(new CustomerProfile("c", "c", 60, 0, 1), recipe, 1, 0, 1));
        for (int i = 0; i < 101 && !machine.IsJammed; i++) machine.Work(1, 1);
        Assert.IsTrue(machine.IsJammed);
        machine.Knock();
        Assert.IsFalse(machine.IsJammed);
    }

    [Test]
    public void Content_has_no_broken_links()
    {
        GameContent content = GameCatalog.Create();
        string[] ingredients = content.Ingredients.Select(ingredient => ingredient.Id).ToArray();
        CollectionAssert.AllItemsAreUnique(ingredients);
        CollectionAssert.AllItemsAreUnique(content.Recipes.Select(recipe => recipe.Id));
        CollectionAssert.AllItemsAreUnique(content.Acts.SelectMany(act => act.Upgrades).Select(upgrade => upgrade.Id));
        CollectionAssert.IsSubsetOf(content.Recipes.SelectMany(recipe => recipe.IngredientIds).Distinct(), ingredients);

        var stats = new RestaurantStats();
        foreach (Upgrade upgrade in content.Acts.SelectMany(act => act.Upgrades)) upgrade.Apply(stats);
        CollectionAssert.IsSubsetOf(stats.UnlockedRecipes, content.Recipes.Select(recipe => recipe.Id));
        CollectionAssert.IsSubsetOf(content.Recipes.Select(recipe => recipe.Id).Where(id => id != "classic"), stats.UnlockedRecipes);
    }
}
