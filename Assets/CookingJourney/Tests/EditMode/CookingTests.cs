using CookingJourney.Core;
using NUnit.Framework;

public class CookingTests
{
    private static readonly CookingCurve Curve = new CookingCurve(5, 7, 10, 14);

    [TestCase(0f, Doneness.Raw)]
    [TestCase(5f, Doneness.Okay)]
    [TestCase(7f, Doneness.Perfect)]
    [TestCase(9.9f, Doneness.Perfect)]
    [TestCase(10f, Doneness.Overdone)]
    [TestCase(14f, Doneness.Burnt)]
    public void Curve_follows_the_design_times(float seconds, Doneness expected) =>
        Assert.AreEqual(expected, Curve.Evaluate(seconds));

    [Test]
    public void Only_the_heated_side_cooks()
    {
        var food = new CookingProcess(Curve, 2);
        food.Advance(8);
        Assert.AreEqual(Doneness.Perfect, food.HeatedSide);
        Assert.AreEqual(Doneness.Raw, food.VisibleSide);
        Assert.IsFalse(food.IsReady);
        Assert.AreEqual(FoodGrade.Rejected, food.Grade);
    }

    [TestCase(8f, 8f, FoodGrade.Perfect)]
    [TestCase(8f, 6f, FoodGrade.Okay)]
    [TestCase(8f, 12f, FoodGrade.Overdone)]
    [TestCase(8f, 20f, FoodGrade.Rejected)]
    public void Worst_side_decides_the_grade(float first, float second, FoodGrade expected)
    {
        var food = new CookingProcess(Curve, 2);
        food.Advance(first);
        food.Flip();
        food.Advance(second);
        Assert.AreEqual(expected, food.Grade);
    }

    [Test]
    public void Burger_needs_bun_filling_bun()
    {
        var burger = new BurgerAssembly();
        var bun = new FoodPortion("bun", FoodGrade.Perfect);
        var patty = new FoodPortion("patty", FoodGrade.Okay);
        Assert.IsFalse(burger.TryAdd(patty), "a filling cannot go first");
        Assert.IsTrue(burger.TryAdd(bun));
        Assert.IsFalse(burger.TryAdd(bun), "an empty burger cannot be closed");
        Assert.IsTrue(burger.TryAdd(patty));
        Assert.IsTrue(burger.TryAdd(bun));
        Assert.IsTrue(burger.IsClosed);
        Assert.IsFalse(burger.TryAdd(patty), "a closed burger is finished");
        Assert.AreEqual(FoodGrade.Okay, burger.ToDish().Grade);
    }

    [Test]
    public void Top_layer_can_be_taken_back_until_the_burger_is_closed()
    {
        var burger = new BurgerAssembly();
        Assert.IsFalse(burger.TryRemoveTop());
        burger.TryAdd(new FoodPortion("bun", FoodGrade.Perfect));
        burger.TryAdd(new FoodPortion("patty", FoodGrade.Perfect));
        Assert.IsTrue(burger.TryRemoveTop());
        Assert.AreEqual(1, burger.Layers.Count);
        burger.TryAdd(new FoodPortion("patty", FoodGrade.Perfect));
        burger.TryAdd(new FoodPortion("bun", FoodGrade.Perfect));
        Assert.IsFalse(burger.TryRemoveTop());
    }

    [Test]
    public void Recipe_ignores_stacking_order_but_not_contents()
    {
        var recipe = new Recipe("garden", "", 1, "bun", "lettuce", "patty", "bun");
        Assert.IsTrue(recipe.Matches(DishOf("bun", "patty", "lettuce", "bun")));
        Assert.IsFalse(recipe.Matches(DishOf("bun", "patty", "bun")));
        Assert.IsFalse(recipe.Matches(DishOf("bun", "patty", "lettuce", "lettuce", "bun")));
    }

    private static Dish DishOf(params string[] ids) =>
        new Dish(System.Array.ConvertAll(ids, id => new FoodPortion(id, FoodGrade.Perfect)));
}
