using System.Collections;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

/// <summary>Loads the kitchen with a save that lives in memory only.</summary>
public abstract class KitchenFixture
{
    protected MemorySaveStore Store { get; private set; }
    protected GameRoot Game { get; private set; }
    protected FoodFactory Food => new FoodFactory(Resources.FindObjectsOfTypeAll<FoodLook>().First(), Game.Session.Content);

    [UnitySetUp]
    public IEnumerator LoadKitchen()
    {
        Store = new MemorySaveStore { Data = GameCatalog.Create().NewGame() };
        yield return ReloadScene();
    }

    [TearDown]
    public void RestoreTime()
    {
        Time.timeScale = 1;
        GameRoot.SaveStoreOverride = null;
        GameRoot.SkipsTitle = false;
    }

    protected IEnumerator ReloadScene(bool skipsTitle = true)
    {
        GameRoot.SaveStoreOverride = Store;
        GameRoot.SkipsTitle = skipsTitle;
        yield return SceneManager.LoadSceneAsync("Kitchen");
        yield return null;
        Game = Object.FindAnyObjectByType<GameRoot>();
    }

    /// <summary>Starts in an act with every upgrade up to it.</summary>
    protected IEnumerator LoadAct(int act, double money = 1e15)
    {
        Store = MemorySaveStore.AtAct(act, money);
        yield return ReloadScene();
    }

    protected void CloseAllScreens()
    {
        foreach (string screen in new[] { "title", "management", "letter", "ending", "credits", "pause" })
            Game.GetComponent<UIDocument>().rootVisualElement.Q(screen).AddToClassList("hidden");
        Object.FindAnyObjectByType<PlayerController>().HasControl = true;
        Time.timeScale = 1;
    }

    protected void Press(string buttonName)
    {
        Button button = Game.GetComponent<UIDocument>().rootVisualElement.Q<Button>(buttonName);
        using NavigationSubmitEvent press = NavigationSubmitEvent.GetPooled();
        press.target = button;
        button.SendEvent(press);
    }

    protected bool IsOpen(string screen) =>
        !Game.GetComponent<UIDocument>().rootVisualElement.Q(screen).ClassListContains("hidden");
}
