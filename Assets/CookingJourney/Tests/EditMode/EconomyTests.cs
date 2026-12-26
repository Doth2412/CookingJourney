using CookingJourney.Core;
using NUnit.Framework;

public class EconomyTests
{
    [TestCase(FoodGrade.Perfect, 0.9f, 13.0)]
    [TestCase(FoodGrade.Perfect, 0.4f, 12.0)]
    [TestCase(FoodGrade.Okay, 0.9f, 10.0)]
    [TestCase(FoodGrade.Overdone, 0.9f, 7.0)]
    [TestCase(FoodGrade.Rejected, 0.9f, 0.0)]
    public void Sale_depends_on_grade_and_speed(FoodGrade grade, float patience, double expected) =>
        Assert.AreEqual(expected, SaleCalculator.Calculate(10, grade, patience, 0.1, 0, 1).Total, 1e-6);

    [Test]
    public void Streak_grows_survives_okay_and_breaks()
    {
        var streak = new PerfectStreak();
        for (int i = 0; i < 20; i++) streak.Register(FoodGrade.Perfect);
        Assert.AreEqual(0.5, streak.Bonus, 1e-6);
        streak.Register(FoodGrade.Okay);
        Assert.AreEqual(20, streak.Count);
        streak.Register(FoodGrade.Overdone);
        Assert.AreEqual(0, streak.Count);
    }

    [Test]
    public void Unpaid_costs_become_debt()
    {
        var wallet = new Wallet(3);
        var debt = new Debt(wallet, 100);
        debt.Charge(5);
        Assert.AreEqual(0, wallet.Balance, 1e-6);
        Assert.AreEqual(102, debt.Remaining, 1e-6);
    }

    [Test]
    public void Paying_everything_raises_paid_off_once()
    {
        var debt = new Debt(new Wallet(150), 100);
        int paidOff = 0;
        debt.PaidOff += () => paidOff++;
        Assert.AreEqual(100, debt.Pay(), 1e-6);
        debt.Pay();
        debt.Forgive(10);
        Assert.AreEqual(1, paidOff);
    }

    [TestCase(4.5, "$4.5")]
    [TestCase(999, "$999")]
    [TestCase(1250, "$1.3K")]
    [TestCase(999999, "$1M")]
    [TestCase(2500000000, "$2.5B")]
    [TestCase(-20, "-$20")]
    public void Money_is_short(double amount, string expected) => Assert.AreEqual(expected, MoneyFormat.Format(amount));
}
