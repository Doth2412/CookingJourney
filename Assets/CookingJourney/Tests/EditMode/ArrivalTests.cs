using System;
using System.Linq;
using CookingJourney.Core;
using NUnit.Framework;

/// <summary>Customers follow the cook: a fast one never waits long for the next order.</summary>
public class ArrivalTests
{
    private static GameSession StartFirstDay(int seed)
    {
        GameContent content = GameCatalog.Create();
        var session = new GameSession(content, content.NewGame(), new Random(seed));
        session.Day.OpenKitchen();
        session.Day.StartService();
        return session;
    }

    [Test]
    public void A_fast_cook_never_waits_long([Values(1, 2, 3, 4)] int seed)
    {
        GameSession session = StartFirstDay(seed);
        ServiceShift shift = session.Day.Shift;
        int expected = session.Day.ExpectedCustomers;
        int served = 0;
        float alone = 0;
        float longestAlone = 0;
        while (session.Day.Phase == DayPhase.Service)
        {
            session.Day.Tick(0.1f);
            CustomerOrder order = shift.Orders.FirstOrDefault(waiting => waiting.PatienceLeft < 0.95f);
            if (order != null && shift.TryServe(order, Dish.Of(order.Recipe.IngredientIds, FoodGrade.Okay))) served++;
            alone = shift.Orders.Any() ? 0 : alone + 0.1f;
            if (shift.IsAcceptingCustomers) longestAlone = Math.Max(longestAlone, alone);
        }
        Assert.AreEqual(expected, served, "the same customers, only sooner");
        Assert.LessOrEqual(longestAlone, 4.2f);
        Assert.Less(shift.ElapsedSeconds, 120, "the day ends with the last customer");
    }

    [Test]
    public void The_second_customer_comes_while_the_first_one_waits()
    {
        GameSession session = StartFirstDay(1);
        for (float time = 0; time < 7; time += 0.1f) session.Day.Tick(0.1f);
        Assert.AreEqual(2, session.Day.Shift.Orders.Count());
        for (float time = 0; time < 8; time += 0.1f) session.Day.Tick(0.1f);
        Assert.AreEqual(2, session.Day.Shift.Orders.Count(), "a slow cook is not flooded");
    }
}
