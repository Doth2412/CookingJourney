using System;
using System.Linq;
using CookingJourney.Core;
using NUnit.Framework;

/// <summary>High prices pay today and cost stars, and stars bring the customers of tomorrow.</summary>
public class ReputationTests
{
    private const int Cheap = 1, Usual = 2, High = 3, Highest = 4;

    private static readonly GameContent Content = GameCatalog.Create();

    private static double ChanceAt(double stars, int tier) =>
        new Reputation(stars).WalkOutChance(Content.PriceTiers[tier], Content.Forecasts[0]);

    [Test]
    public void Higher_prices_send_more_people_away()
    {
        Assert.AreEqual(0, ChanceAt(3, Cheap));
        Assert.Less(ChanceAt(3, Usual), ChanceAt(3, High));
        Assert.Less(ChanceAt(3, High), ChanceAt(3, Highest));
    }

    [Test]
    public void Good_stars_bring_people_who_mind_prices_less()
    {
        Assert.Less(ChanceAt(5, High), ChanceAt(3, High));
        Assert.Less(ChanceAt(3, High), ChanceAt(1, High));
        Assert.Greater(new Reputation(5).TrafficFactor, new Reputation(1).TrafficFactor);
    }

    [Test]
    public void Nobody_minds_prices_on_payday()
    {
        Forecast payday = Content.Forecasts.Single(forecast => forecast.IgnoresHighPrices);
        Assert.AreEqual(0, new Reputation(1).WalkOutChance(Content.PriceTiers[Highest], payday));
    }

    [Test]
    public void The_same_dish_gets_more_stars_when_it_was_cheap()
    {
        Assert.AreEqual(5, Reputation.StarsFor(FoodGrade.Perfect, 1));
        Assert.Less(Reputation.StarsFor(FoodGrade.Perfect, 1.6), 4);
        Assert.Greater(Reputation.StarsFor(FoodGrade.Okay, 0.8), Reputation.StarsFor(FoodGrade.Okay, 1));
    }

    [Test]
    public void Saves_from_before_there_were_stars_start_in_the_middle() =>
        Assert.AreEqual(Reputation.StartingStars, new Reputation(0).Stars);

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void The_highest_price_every_day_loses_to_fair_prices(int act)
    {
        double greedy = ProfitAfterTheFirstDays(act, Highest, out double greedyStars);
        double fair = ProfitAfterTheFirstDays(act, Usual, out double fairStars);
        Assert.Less(greedyStars, 3);
        Assert.Greater(fairStars, 4);
        Assert.Less(greedy, fair, $"stars {greedyStars:0.0} and {fairStars:0.0}");
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void A_good_name_can_be_cashed_in_for_a_day(int act)
    {
        double greedy = 0;
        double fair = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            greedy += FirstDayProfit(act, Highest, seed);
            fair += FirstDayProfit(act, Usual, seed);
        }
        Assert.Greater(greedy, fair);
    }

    private static double FirstDayProfit(int act, int tier, int seed)
    {
        GameSession session = RichSession(act, 5, seed);
        PlayDay(session, tier);
        return session.Day.Yesterday.Profit;
    }

    private static double ProfitAfterTheFirstDays(int act, int tier, out double stars)
    {
        const int daysToSettle = 5;
        double profit = 0;
        stars = 0;
        const int seeds = 3;
        for (int seed = 1; seed <= seeds; seed++)
        {
            GameSession session = RichSession(act, Reputation.StartingStars, seed);
            for (int day = 0; day < daysToSettle * 2; day++)
            {
                PlayDay(session, tier);
                if (day >= daysToSettle) profit += session.Day.Yesterday.Profit;
            }
            stars += session.Reputation.Stars / seeds;
        }
        return profit;
    }

    private static void PlayDay(GameSession session, int tier)
    {
        session.Menu.SetTier(tier);
        session.Pantry.TryBuy(session.Day.RestockPlan, 1);
        new PlayerBot(session).PlayDay();
    }

    private static GameSession RichSession(int act, double stars, int seed)
    {
        SaveData save = Content.NewGame();
        save.Act = act;
        save.Money = 1e13;
        save.Debt = Content.Acts[act].Debt;
        save.Rating = stars;
        save.Upgrades = Content.Acts.Take(act).SelectMany(reached => reached.Upgrades).Select(upgrade => upgrade.Id).ToArray();
        return new GameSession(Content, save, new Random(seed));
    }
}
