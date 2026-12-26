using System.Collections;
using CookingJourney.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public sealed class TitleTests : KitchenFixture
{
    private static PlayerController Player => Object.FindAnyObjectByType<PlayerController>();

    [UnityTest]
    public IEnumerator Continue_leaves_the_title_and_hands_over_control()
    {
        yield return ReloadScene(skipsTitle: false);
        Assert.IsTrue(IsOpen("title"));
        Assert.IsFalse(IsOpen("hud"));
        Assert.IsFalse(Player.HasControl);
        Press("title-continue");
        yield return null;
        Assert.IsFalse(IsOpen("title"));
        Assert.IsTrue(IsOpen("hud"));
        Assert.IsTrue(Player.HasControl);
        Assert.IsNotNull(Camera.main, "the player sees through their own eyes again");
        Assert.AreEqual(1, Time.timeScale);
    }

    [UnityTest]
    public IEnumerator First_game_starts_with_the_letter_after_the_title()
    {
        Store.Data = null;
        yield return ReloadScene(skipsTitle: false);
        Assert.IsFalse(IsOpen("letter"));
        Press("title-new");
        yield return null;
        Assert.IsTrue(IsOpen("letter"));
    }

    [UnityTest]
    public IEnumerator New_game_asks_before_it_deletes_the_save()
    {
        Store.Data.Day = 9;
        yield return ReloadScene(skipsTitle: false);
        Press("title-new");
        yield return null;
        Assert.AreEqual(9, Store.Data.Day);
        Press("title-new");
        yield return null;
        yield return null;
        Assert.IsNull(Store.Data);
    }

    [UnityTest]
    public IEnumerator Settings_return_to_the_title()
    {
        yield return ReloadScene(skipsTitle: false);
        Press("title-settings");
        Assert.IsTrue(IsOpen("pause"));
        Press("resume");
        Assert.IsTrue(IsOpen("title"));
        Assert.IsFalse(Player.HasControl);
    }
}
