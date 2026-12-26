using System.Collections;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;

/// <summary>Uses a virtual mouse and keyboard, so aiming and clicking are tested as well.</summary>
public class PlayerInputTests : KitchenFixture
{
    private Mouse mouse;
    private Keyboard keyboard;
    private InputSettings.BackgroundBehavior oldBackground;
    private InputSettings.EditorInputBehaviorInPlayMode oldEditorInput;

    [SetUp]
    public void AddDevices()
    {
        oldBackground = InputSystem.settings.backgroundBehavior;
        oldEditorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        mouse = InputSystem.AddDevice<Mouse>();
        keyboard = InputSystem.AddDevice<Keyboard>();
    }

    [TearDown]
    public void RemoveDevices()
    {
        InputSystem.RemoveDevice(mouse);
        InputSystem.RemoveDevice(keyboard);
        InputSystem.settings.backgroundBehavior = oldBackground;
        InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorInput;
    }

    [UnityTest]
    public IEnumerator Everything_can_be_aimed_at([Values(0, 1, 2, 3)] int act)
    {
        yield return LoadAct(act);
        foreach (Interactable target in Object.FindObjectsByType<Interactable>())
        {
            yield return AimAt(target);
            Assert.AreSame(target, Interactor.Target, $"looking at {target.name}");
        }
    }

    [UnityTest]
    [Timeout(60000)]
    public IEnumerator Player_cooks_and_serves_with_the_mouse()
    {
        IngredientCrate buns = Crate("bun");
        IngredientCrate patties = Crate("patty");
        CookingSlot slot = Object.FindObjectsByType<CookingSlot>().First();
        AssemblyBoard board = Object.FindAnyObjectByType<AssemblyBoard>();

        yield return ClickOn(Object.FindAnyObjectByType<OpenSign>());
        Assert.AreEqual(DayPhase.Prep, Game.Session.Day.Phase);
        yield return ClickOn(patties);
        yield return ClickOn(slot);
        yield return Cook(slot);
        yield return ClickOn(slot);
        yield return Cook(slot);

        yield return ClickOn(buns);
        yield return ClickOn(board);
        yield return ClickOn(slot);
        yield return ClickOn(board);
        yield return ClickOn(buns);
        yield return ClickOn(board);
        yield return ClickOn(Object.FindAnyObjectByType<ServiceBell>());
        Assert.AreEqual(DayPhase.Service, Game.Session.Day.Phase);

        CustomerLine line = Object.FindAnyObjectByType<CustomerLine>();
        Time.timeScale = 10;
        while (!line.Waiting.Any()) yield return null;
        yield return new WaitForSeconds(4);
        Time.timeScale = 1;
        yield return ClickOn(board);
        yield return ClickOn(line.Waiting.First());
        Assert.AreEqual(1, Game.Session.Day.Ledger.Served);
    }

    [UnityTest]
    public IEnumerator Keyboard_walks_and_escape_pauses()
    {
        Vector3 start = Interactor.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.A));
        yield return new WaitForSeconds(0.4f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        Assert.Greater(Vector3.Distance(start, Interactor.transform.position), 0.5f);

        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Escape));
        yield return null;
        yield return null;
        Assert.IsTrue(IsOpen("pause"));
    }

    private static PlayerInteractor Interactor => Object.FindAnyObjectByType<PlayerInteractor>();

    private static IngredientCrate Crate(string id) =>
        Object.FindObjectsByType<IngredientCrate>().Single(crate => crate.IngredientId == id);

    private static IEnumerator Cook(CookingSlot slot)
    {
        Time.timeScale = 5;
        while (slot.Item.Cooking.HeatedSide != Doneness.Perfect) yield return null;
        Time.timeScale = 1;
    }

    private static Vector3 StandingPlaceFor(Vector3 target)
    {
        bool isMachine = target.x < -3 && target.z > -1;
        if (isMachine) return new Vector3(target.x, 0.05f, 2.2f);
        bool isInFirstKitchen = Mathf.Abs(target.x) < 3;
        return isInFirstKitchen ? new Vector3(Mathf.Clamp(target.x, -2, 2), 0.05f, -0.4f) : new Vector3(target.x, 0.05f, -0.5f);
    }

    /// <summary>Stands where a player could stand and looks at the middle of the target.</summary>
    private static IEnumerator AimAt(Interactable target)
    {
        Transform player = Interactor.transform;
        Vector3 center = target.GetComponentInChildren<Collider>().bounds.center;
        player.GetComponent<CharacterController>().enabled = false;
        player.position = StandingPlaceFor(center);
        Transform eye = Camera.main.transform.parent;
        Vector3 angles = Quaternion.LookRotation(center - eye.position).eulerAngles;
        float pitch = Mathf.DeltaAngle(0, angles.x);
        player.rotation = Quaternion.Euler(0, angles.y, 0);
        eye.localRotation = Quaternion.Euler(pitch, 0, 0);
        player.GetComponent<PlayerController>().enabled = false;
        Physics.SyncTransforms();
        yield return null;
    }

    private IEnumerator ClickOn(Interactable target)
    {
        yield return AimAt(target);
        Assert.IsNotNull(Interactor.Prompt, $"{target.name} offers nothing to do");
        InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState());
        yield return null;
    }
}
