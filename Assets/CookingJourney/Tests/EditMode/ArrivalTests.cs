using System;
using System.Linq;
using CookingJourney.Core;
using NUnit.Framework;

/// <summary>The door stays open for the whole day, and customers follow the cook.</summary>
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
        Assert.LessOrEqual(longestAlone, 9.5f);
        Assert.Greater(served, 15, "a fast cook sells more than the usual crowd");
        Assert.GreaterOrEqual(shift.ElapsedSeconds, session.Content.ServiceSeconds, "the day never ends early");
    }

    [Test]
    public void The_second_customer_comes_while_the_first_one_waits()
    {
        GameSession session = StartFirstDay(1);
        for (float time = 0; time < 12; time += 0.1f) session.Day.Tick(0.1f);
        Assert.AreEqual(2, session.Day.Shift.Orders.Count());
        for (float time = 0; time < 5; time += 0.1f) session.Day.Tick(0.1f);
        Assert.LessOrEqual(session.Day.Shift.Orders.Count(), 3, "a slow cook is not flooded");
    }

    [Test]
    public void The_number_of_customers_differs_from_day_to_day()
    {
        int[] crowds = Enumerable.Range(1, 8).Select(seed =>
        {
            GameSession session = StartFirstDay(seed);
            int arrived = 0;
            session.Day.Shift.OrderPlaced += order => arrived++;
            while (session.Day.Phase == DayPhase.Service) session.Day.Tick(0.1f);
            return arrived + session.Day.Yesterday.PutOff;
        }).ToArray();
        Assert.Greater(crowds.Distinct().Count(), 2, string.Join(", ", crowds));
    }
}
