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
    protected sealed class MemoryStore : ISaveStore
    {
        public SaveData Data;
        public SaveData Load() => Data;
        public void Save(SaveData data) => Data = data;
        public void Delete() => Data = null;
    }

    protected MemoryStore Store { get; private set; }
    protected GameRoot Game { get; private set; }

    [UnitySetUp]
    public IEnumerator LoadKitchen()
    {
        Store = new MemoryStore { Data = GameCatalog.Create().NewGame() };
        yield return ReloadScene();
    }

    [TearDown]
    public void RestoreTime()
    {
        Time.timeScale = 1;
        GameRoot.SaveStoreOverride = null;
        GameRoot.SkipsTitle = false;
    }

    protected IEnumerator ReloadScene()
    {
        GameRoot.SaveStoreOverride = Store;
        GameRoot.SkipsTitle = true;
        yield return SceneManager.LoadSceneAsync("Kitchen");
        yield return null;
        Game = Object.FindAnyObjectByType<GameRoot>();
    }

    /// <summary>Starts in an act with every upgrade up to it.</summary>
    protected IEnumerator LoadAct(int act, double money = 1e15)
    {
        GameContent content = GameCatalog.Create();
        Store.Data = content.NewGame();
        Store.Data.Act = act;
        Store.Data.Money = money;
        Store.Data.Debt = content.Acts[act].Debt;
        Store.Data.Upgrades = content.Acts.Take(act + 1).SelectMany(reached => reached.Upgrades).Select(upgrade => upgrade.Id).ToArray();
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
