# Unity 6.7 LTS — Current Best Practices

**Last verified:** 2026-12-27 against 6000.7.1f1

## C# 9

Unity 6.7 compiles C# 9.0. File-scoped namespaces, `global using`, `required` and
raw string literals are not available.

`record` and `init` need this type declared once in the project, otherwise they
fail with CS0518. Unity cannot serialize records, so never use them for Inspector
or save data that goes through Unity serialization.

```csharp
namespace System.Runtime.CompilerServices { internal static class IsExternalInit { } }
```

Dictionaries serialize in the Inspector since 6.6, if the field has
`[SerializeField]` and is declared as `Dictionary<TKey, TValue>`.

## Static state

Domain reload is off when entering Play mode, so statics keep their old values and
events keep their old subscribers. Prefer instance state. When a static is needed,
reset it:

```csharp
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public partial class OrderEvents : MonoBehaviour { // must be partial
    [AutoStaticsCleanup] public static int servedCount = 0;
    [AutoStaticsCleanup] public static event System.Action OrderServed;

    public static void RaiseServed() { servedCount++; OrderServed?.Invoke(); }
}
```

## Async

Use `Awaitable` for frame-based async work. Pass `destroyCancellationToken` so the
work stops with the object. An `Awaitable` can be awaited only once.

```csharp
public class StoveTimer : MonoBehaviour {
    async Awaitable Cook(float seconds) {
        await Awaitable.WaitForSecondsAsync(seconds, destroyCancellationToken);
        Debug.Log("Done");
    }
}
```

## Input

This project uses the Input System only. `Assets/InputSystem_Actions.inputactions`
is the project-wide asset, available as `InputSystem.actions`.

```csharp
public class PlayerMove : MonoBehaviour {
    InputAction move;
    void Awake() => move = InputSystem.actions.FindAction("Player/Move");
    void Update() {
        Vector2 value = move.ReadValue<Vector2>();
        transform.Translate(new Vector3(value.x, 0, value.y) * Time.deltaTime);
    }
}
```

## Data

Keep recipes, ingredients and tuning values in ScriptableObjects. Do not change
them at runtime: in the Editor those changes persist in the asset.

## Assets

Direct Inspector references are fine for a small project. Move to Addressables
when load time, memory or downloadable content requires it.

## UI

UI Toolkit suits screen-space menus and HUD, and supports world space. uGUI is
fully supported and is still needed for lit world-space UI. See `modules/ui.md`.

## Rendering

Use URP. Custom passes use RenderGraph:

```csharp
class MyPass : ScriptableRenderPass {
    class PassData { }
    public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
        var resources = frameData.Get<UniversalResourceData>();
        using (var builder = renderGraph.AddRasterRenderPass<PassData>("My Pass", out var passData)) {
            builder.SetRenderAttachment(resources.activeColorTexture, 0);
            builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => {
                // context.cmd draw calls
            });
        }
    }
}
```

HDRP custom passes are a different API (`CustomPass` with
`Execute(CustomPassContext ctx)`) and do not apply to this project.

## Performance

Profile first. For heavy work over large arrays, use Burst jobs:

```csharp
[BurstCompile]
struct MoveJob : IJobParallelFor {
    public NativeArray<float3> Positions;
    [ReadOnly] public NativeArray<float3> Velocities;
    public float DeltaTime;
    public void Execute(int index) => Positions[index] += Velocities[index] * DeltaTime;
}
```

Dispose native containers. Pool objects that spawn often with `ObjectPool<T>`
from `UnityEngine.Pool`.

## Diagnostics

```csharp
public class Checks : MonoBehaviour {
    [System.Diagnostics.Conditional("UNITY_INCLUDE_INSTRUMENTATION")]
    static void Trace(string message) => Debug.Log(message);
    void Start() {
#if UNITY_ENABLE_CHECKS
        Debug.Assert(transform != null);
#endif
        Trace("started");
    }
}
```

## Tests

Use Unity Test Framework. From the command line:

`<Unity editor> -runTests -batchmode -projectPath <path> -testPlatform EditMode -testResults <file>`

- Use the full path to the editor executable. Do not add `-quit`.
- The project cannot be open in another Editor at the same time.
- Read the results file. A run with `testcasecount="0"` tested nothing, even if it
  reports `Passed`.

## Stack summary

| Area | Use | Avoid |
|------|-----|-------|
| Input | Input System | `Input` |
| UI | UI Toolkit or uGUI, one per screen | IMGUI at runtime |
| Rendering | URP with RenderGraph | Built-In pipeline |
| Finding objects | Inspector references, events | `Find*` calls in `Update` |
| ECS | Only for thousands of entities | ECS for a small game |

**Sources:** offline manual, `csharp-compiler.html`, `domain-reloading.html`,
`script-serialization-dictionaries.html`, `async-awaitable-introduction.html`
