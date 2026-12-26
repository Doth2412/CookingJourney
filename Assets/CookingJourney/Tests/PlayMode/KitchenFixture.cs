using System.Collections;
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
        Store = new MemoryStore { Data = ActOneContent.Create().NewGame() };
        yield return ReloadScene();
    }

    [TearDown]
    public void RestoreTime()
    {
        Time.timeScale = 1;
        GameRoot.SaveStoreOverride = null;
    }

    protected IEnumerator ReloadScene()
    {
        GameRoot.SaveStoreOverride = Store;
        yield return SceneManager.LoadSceneAsync("Kitchen");
        yield return null;
        Game = Object.FindAnyObjectByType<GameRoot>();
    }

    protected bool IsOpen(string screen) =>
        !Game.GetComponent<UIDocument>().rootVisualElement.Q(screen).ClassListContains("hidden");
}
