using System.Collections;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

/// <summary>The verbs of acts two to four, the machines and the endings, played in the real scene.</summary>
public class LaterActTests : KitchenFixture
{
    private static PlayerInteractor Interactor => Object.FindAnyObjectByType<PlayerInteractor>();
    private static PlayerHand Hand => Object.FindAnyObjectByType<PlayerHand>();
    private static CustomerLine Line => Object.FindAnyObjectByType<CustomerLine>();
    private FoodFactory Food => new FoodFactory(Resources.FindObjectsOfTypeAll<FoodLook>().First(), Game.Session.Content);

    private static void LookAt(Vector3 from, Vector3 target)
    {
        Transform player = Interactor.transform;
        player.GetComponent<PlayerController>().enabled = false;
        player.GetComponent<CharacterController>().enabled = false;
        player.position = from;
        Transform head = Camera.main.transform.parent;
        head.rotation = Quaternion.LookRotation(target - head.position);
    }

    private IEnumerator StartShift(int act, params string[] menu)
    {
        yield return LoadAct(act);
        foreach (string id in menu)
            if (!Game.Session.Menu.IsSelected(Game.Session.Menu.Find(id))) Game.Session.Menu.TryToggle(Game.Session.Menu.Find(id));
        foreach (Recipe recipe in Game.Session.Menu.Selected.Where(recipe => !menu.Contains(recipe.Id)).ToArray()) Game.Session.Menu.TryToggle(recipe);
        Game.Session.Pantry.TryBuy(Game.Session.Day.RestockPlan, 1);
        Game.Session.Day.OpenKitchen();
        Game.Session.Day.StartService();
    }

    private static IEnumerator WaitForCustomer(System.Func<CustomerAvatar, bool> isWanted)
    {
        Time.timeScale = 10;
        for (float waited = 0; waited < 200 && !Line.Waiting.Any(isWanted); waited += Time.deltaTime) yield return null;
        Time.timeScale = 1;
        Assert.IsTrue(Line.Waiting.Any(isWanted), "no such customer came");
    }

    [UnityTest]
    [Timeout(60000)]
    public IEnumerator Thrown_food_is_served_and_misses_make_a_mess()
    {
        yield return StartShift(1, "triple");
        yield return WaitForCustomer(avatar => !avatar.Order.IsClaimedByMachine && avatar.Order.Recipe.Id == "triple");
        CustomerAvatar customer = Line.Waiting.First(avatar => !avatar.Order.IsClaimedByMachine && avatar.Order.Recipe.Id == "triple");
        yield return new WaitForSeconds(0.5f);
        Hand.Take(Food.CreateDish(Dish.Of(customer.Order.Recipe.IngredientIds, FoodGrade.Perfect), Vector3.zero));
        int served = Game.Session.Day.Ledger.Served;
        LookAt(new Vector3(0, 0.05f, -0.4f), customer.AimPoint);
        Interactor.Current.PressSpecial();
        Assert.IsTrue(Hand.IsEmpty);
        yield return new WaitForSeconds(1.5f);
        Assert.Greater(Game.Session.Day.Ledger.Served, served);

        Hand.Take(Food.CreateIngredient(Game.Session.Pantry.Find("tomato"), Vector3.zero));
        LookAt(new Vector3(0, 0.05f, -0.4f), new Vector3(0, 5, -2));
        Interactor.Current.PressSpecial();
        yield return new WaitForSeconds(1.5f);
        Assert.IsEmpty(Object.FindObjectsByType<IngredientItem>(), "a miss is gone");
    }

    [UnityTest]
    [Timeout(60000)]
    public IEnumerator Machines_deliver_and_the_hose_seasons_on_the_way()
    {
        yield return StartShift(2, "classic", "long-fries");
        Time.timeScale = 5;
        float waited = 0;
        while (!Object.FindObjectsByType<DeliveryView>().Any() && (waited += Time.deltaTime) < 120) yield return null;
        Time.timeScale = 1;
        yield return new WaitForSeconds(1);
        DeliveryView dish = Object.FindObjectsByType<DeliveryView>().First();
        Interactor.Select(ToolKind.SauceHose);
        LookAt(new Vector3(0, 0.05f, 3), dish.transform.position);
        Interactor.Current.Hold(0.1f);
        Assert.IsFalse(dish.CanSeason, "it is seasoned now");
        Time.timeScale = 5;
        yield return new WaitForSeconds(12);
        Assert.Greater(Game.Session.Day.Ledger.Perfect, 0);
    }

    [UnityTest]
    [Timeout(90000)]
    public IEnumerator Gun_glove_and_robot_boards_feed_a_crowd()
    {
        yield return StartShift(3, "classic", "zero-g", "black-hole");
        CookingSlot[] slots = Object.FindObjectsByType<CookingSlot>().Where(slot => slot.Accepts("patty")).ToArray();
        Assert.AreEqual(24, slots.Length);
        Vector3 stand = new Vector3(0, 0.05f, 6);
        Vector3 griddle = new Vector3(-4.9f, 0.9f, -1.75f);
        Time.timeScale = 3;
        for (float time = 0; time < 60 && Game.Session.Day.Phase == DayPhase.Service; time += Time.deltaTime)
        {
            LookAt(stand, griddle);
            Interactor.Select(ToolKind.PattyGun);
            Interactor.Current.Hold(Time.deltaTime);
            if (slots.Any(slot => slot.WantsFlip && slot.Item.Cooking.HeatedSide == Doneness.Perfect)) Interactor.Current.PressSpecial();
            Interactor.Select(ToolKind.GravityGlove);
            Interactor.Current.Hold(Time.deltaTime);
            LookAt(stand, new Vector3(5.5f, 1.1f, 0.8f));
            Interactor.Current.Hold(Time.deltaTime);
            if (Hand.Items.Count > 3) Interactor.Current.PressSpecial();
            yield return null;
        }
        string state = $"held {string.Join(", ", Hand.Items.Select(item => item.DisplayName))}; cooking {slots.Count(slot => slot.Item != null)}, " +
            $"ready {slots.Count(slot => slot.HasFood)}, waiting {Line.Waiting.Count()}, served {Game.Session.Day.Ledger.Served}";
        Assert.Greater(Game.Session.Day.Ledger.Perfect, 8, state);
    }

    [UnityTest]
    [Timeout(60000)]
    public IEnumerator A_knock_repairs_a_jammed_machine()
    {
        yield return StartShift(2, "classic");
        Machine machine = null;
        Time.timeScale = 15;
        float waited = 0;
        while (machine == null && (waited += Time.deltaTime) < 220)
        {
            machine = Game.Session.Day.Machines.Machines.FirstOrDefault(candidate => candidate.IsJammed);
            yield return null;
        }
        Time.timeScale = 1;
        Assert.IsNotNull(machine, "nothing jammed");
        MachineStation station = Object.FindObjectsByType<MachineStation>().Single(candidate => candidate.MachineId == machine.Spec.Id);
        Assert.IsNotNull(station.GetPrompt(Hand));
        station.Interact(Hand);
        Assert.IsFalse(machine.IsJammed);
    }

    [UnityTest]
    public IEnumerator Each_paid_debt_opens_a_bigger_restaurant([Values(0, 1, 2)] int act)
    {
        yield return LoadAct(act);
        Game.Session.Debt.Pay();
        yield return null;
        Assert.AreEqual(act + 1, Game.Session.Campaign.ActIndex);
        Assert.AreEqual(act + 1, Store.Data.Act, "the new act is saved");
        Assert.IsTrue(IsOpen("letter"));
        Assert.IsNotNull(GameObject.Find(new[] { "Restaurant", "Complex", "Megastructure" }[act]));
        Assert.IsNull(GameObject.Find("First shop"));
    }

    [UnityTest]
    [Timeout(60000)]
    public IEnumerator Returning_the_recipe_plays_the_epilogue_to_the_credits()
    {
        yield return LoadAct(3);
        Game.Session.Debt.Pay();
        Assert.IsTrue(IsOpen("letter"), "the truth comes first");
        Press("letter-close");
        Assert.IsTrue(IsOpen("ending"));
        Press("ending-return");
        Assert.IsTrue(Game.Session.Campaign.IsEpilogue);
        CloseAllScreens();
        yield return null;
        Assert.IsNotNull(GameObject.Find("First shop"), "the old counter is back");
        Assert.AreEqual(Ending.ReturnedRecipe, Store.Data.Ending);

        var bot = new KitchenBot();
        bot.Click(Object.FindAnyObjectByType<OpenSign>());
        bot.Click(Object.FindAnyObjectByType<ServiceBell>());
        Time.timeScale = 10;
        while (Game.Session.Day.Phase == DayPhase.Service)
        {
            bot.Act();
            yield return null;
        }
        Assert.IsTrue(Game.Session.Campaign.IsEpilogueOver);
        Assert.IsTrue(IsOpen("letter"), "his last words");
        Press("letter-close");
        Assert.IsTrue(IsOpen("credits"), "the game ends");
        StringAssert.Contains("ngày đứng bếp", Game.GetComponent<UIDocument>().rootVisualElement.Q<Label>("credits-stats").text);
    }

    [UnityTest]
    public IEnumerator Keeping_the_recipe_starts_the_endless_mode()
    {
        yield return LoadAct(3);
        Game.Session.Debt.Pay();
        Game.Session.Campaign.KeepRecipe();
        yield return null;
        Assert.IsTrue(Game.Session.Campaign.IsEndless);
        Assert.IsNotNull(GameObject.Find("Megastructure"));
        CloseAllScreens();
        Game.Session.Debt.Pay();
        yield return null;
        Assert.AreEqual(2, Game.Session.Campaign.EndlessLevel);
    }
}
