# CookingJourney

First-person incremental burger restaurant. Unity 6.7 (6000.7.1f1), URP, PC.
The design is in `docs/design/game-design.md` (Vietnamese). Section 17 lists where the build differs from it.
Unity API notes for this version are in `docs/engine-reference/`.

## Code layout (`Assets/CookingJourney/`)

| Assembly | Folder | Holds |
|---|---|---|
| `CookingJourney.Core` | `Scripts/Core` | All game rules in plain C#. It cannot reference UnityEngine |
| `CookingJourney.Game` | `Scripts/Game` | MonoBehaviours and UI. They show the rules and pass input to them |
| `CookingJourney.Editor` | `Scripts/Editor` | Builds the grey-box scene |

Dependencies only go up this table: Editor → Game → Core.

- `GameSession` connects the rules for one save. `GameRoot` connects the scene to the session.
- Stations get what they need through `Interactable.Construct(GameServices)`. No singletons and no static state.
- Rules raise events (`Changed`, `PhaseChanged`, `OrderPlaced`). Views listen. Rules never call views.

## How to add things

- **Ingredient, dish, upgrade or letter:** add it to its act in `Core/Content` (`ActOne` to `ActFour`). Customers and forecasts are in `GameCatalog`, the two endings in `Endings`.
- **An ingredient** also needs a `FoodLook` entry (`KitchenAssets`) and a crate (`KitchenSceneBuilder` or `ExpansionBuilder`). A customer also needs a look (`KitchenSceneBuilder.BuildCustomers`).
- **New upgrade effect:** add a method to `Effects` and a value to `RestaurantStats`.
- **New thing to click:** derive from `Interactable`.
- **New tool in the hand:** derive from `Tool` and add a `ToolKind`.
- **New machine:** add a `MachineSpec` through an upgrade, and place it in `ExpansionBuilder.BuildMachines`.
- **Management section:** derive from `ManagementPanel`.
- **Kitchen layout:** `KitchenSceneBuilder` holds the first kitchen, which never moves. `ExpansionBuilder` holds what acts two to four add. `SceneKit.Show` says in which acts, and with which dish or upgrade, an object exists. After an edit, run the menu item **Cooking Journey > Rebuild Kitchen Scene**. Rebuilding replaces the scene, so changes made by hand in it are lost.

## Rules

- C# 9. Small classes with one responsibility. Names say what things do; comments only say why.
- Put a rule in Core with an EditMode test. Put a scene interaction in Game with a PlayMode test.
- Input System only. The old `Input` class throws.
- Domain reload is off in Play mode, so avoid static state. If it is needed, mark it `[AutoStaticsCleanup]`.
- Player-facing text is Vietnamese.

## Tests

Run them in Window > General > Test Runner.
EditMode covers the rules, including a bot that finishes the whole campaign.
PlayMode loads the Kitchen scene in any act (`KitchenFixture.LoadAct`): bots play a day, use every tool and reach both endings.

## Build

**Cooking Journey > Build for Windows** writes `Builds/Windows/CookingJourney.exe`. Git ignores that folder.
The build also rewrites a few files in `Assets/Settings` and `ProjectSettings`.
