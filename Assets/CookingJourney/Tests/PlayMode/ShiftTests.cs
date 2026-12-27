using System.Collections;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class ShiftTests : KitchenFixture
{
    private const float Speed = 20;

    [UnityTest]
    [Timeout(90000)]
    public IEnumerator Bot_plays_a_whole_day()
    {
        var bot = new KitchenBot();
        double moneyBefore = Game.Session.Wallet.Balance;
        bot.Click(Object.FindAnyObjectByType<OpenSign>());
        bot.Click(Object.FindAnyObjectByType<ServiceBell>());
        Time.timeScale = Speed;
        while (Game.Session.Day.Phase == DayPhase.Service)
        {
            bot.Act();
            yield return null;
        }

        DayLedger day = Game.Session.Day.Yesterday;
        Assert.Greater(day.Served, 9, "served");
        Assert.AreEqual(day.Served, day.Perfect, "perfect");
        Assert.AreEqual(0, day.Lost, "lost");
        Assert.Greater(Game.Session.Wallet.Balance, moneyBefore + 30);
        Assert.AreEqual(2, Store.Data.Day, "the new day is saved");
        Assert.IsTrue(IsOpen("management"), "management opens after the shift");
        Assert.AreEqual(0, Time.timeScale, "time stops while managing");
        yield return null;
        Assert.IsEmpty(Object.FindObjectsByType<IngredientItem>(), "leftovers are cleared");
    }

    [UnityTest]
    public IEnumerator High_prices_send_people_away_and_cost_stars()
    {
        Game.Session.Menu.SetTier(Game.Session.Menu.Tiers.Count - 1);
        int complaints = 0;
        Object.FindAnyObjectByType<CustomerLine>().PricesRefused += head => complaints++;
        Game.Session.Day.OpenKitchen();
        Game.Session.Day.StartService();
        CloseAllScreens();
        Time.timeScale = Speed;
        float giveUpAt = Time.realtimeSinceStartup + 20;
        while (complaints == 0 && Time.realtimeSinceStartup < giveUpAt) yield return null;

        Assert.Greater(complaints, 0, "someone reads the prices out loud");
        PriceGrumbler grumbler = Object.FindAnyObjectByType<PriceGrumbler>();
        Assert.IsNotNull(grumbler, "they can be seen");
        Assert.Less(Game.Session.Reputation.Stars, Reputation.StartingStars);
        while (grumbler != null && Time.realtimeSinceStartup < giveUpAt) yield return null;
        Assert.IsTrue(grumbler == null, "they walk out again");
    }

    [UnityTest]
    public IEnumerator Upgrades_change_the_room()
    {
        Assert.AreEqual(2, CountActiveGriddleSlots());
        Assert.IsNull(GameObject.Find("Fryer"), "nothing is unlocked yet");
        Store.Data.Upgrades = GameCatalog.Create().Acts[0].Upgrades.Select(upgrade => upgrade.Id).ToArray();
        yield return ReloadScene();
        Assert.AreEqual(6, CountActiveGriddleSlots());
        Assert.IsNotNull(GameObject.Find("Fryer"));
        Assert.IsNotNull(GameObject.Find("Drink machine"));
    }

    [UnityTest]
    public IEnumerator New_game_starts_with_the_letter()
    {
        Store.Data = null;
        yield return ReloadScene();
        Assert.IsTrue(IsOpen("letter"));
        Assert.AreEqual(1, Game.Session.Day.Day);
    }

    [UnityTest]
    public IEnumerator Paying_the_debt_delivers_the_recipe_letter()
    {
        Game.Session.Wallet.Earn(5000);
        Game.Session.Debt.Pay();
        yield return null;
        Assert.IsTrue(IsOpen("letter"));
    }

    private static int CountActiveGriddleSlots() =>
        GameObject.Find("Restaurant/Act1_Additions/Griddle").GetComponentsInChildren<CookingSlot>().Length;
}
