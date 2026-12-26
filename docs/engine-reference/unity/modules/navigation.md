# Unity 6.7 — Navigation

**Last verified:** 2026-12-27 (AI Navigation 2.0.17)
**Not installed in this project.** Needs `com.unity.ai.navigation`.

## Bake a NavMesh

The old "Navigation Static" checkbox and Bake tab are not the workflow anymore.

1. `GameObject > AI > NavMesh Surface`
2. Set the agent type and included layers
3. Click **Bake** on the component

`Window > AI > Navigation` has two tabs: **Agents** (radius, height, slope, step)
and **Areas** (area costs). Use `NavMesh Modifier` to change or exclude objects.

## Move an agent

```csharp
public class Customer : MonoBehaviour {
    [SerializeField] Transform table;
    NavMeshAgent agent;

    void Awake() => agent = GetComponent<NavMeshAgent>();
    void Start() => agent.SetDestination(table.position);

    public bool HasArrived =>
        !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
}
```

- Call `SetDestination` when the target changes, not every frame.
- `agent.pathStatus` is `PathPartial` when the target cannot be reached.
- `agent.ResetPath()` stops movement.

Check a path without moving:

```csharp
var path = new NavMeshPath();
bool reachable = agent.CalculatePath(target.position, path)
    && path.status == NavMeshPathStatus.PathComplete;
```

## Obstacles

Use `NavMeshObstacle` with `carving = true` for things that stay in place for a
while, such as moved furniture. Leave carving off for things that move constantly.

## Links between surfaces

`OffMeshLink` is deprecated. Use `NavMeshLink` (`GameObject > AI > NavMesh Link`).
Agents still report traversal through `agent.isOnOffMeshLink`,
`agent.currentOffMeshLinkData` and `agent.CompleteOffMeshLink()`.

## Bake at runtime

```csharp
public class KitchenNavigation : MonoBehaviour {
    [SerializeField] Unity.AI.Navigation.NavMeshSurface surface;
    void Start() => surface.BuildNavMesh();
    public AsyncOperation Refresh() => surface.UpdateNavMesh(surface.navMeshData);
}
```

## Low-level queries in jobs

`UnityEngine.Experimental.AI` is obsolete. The replacement is
`Unity.AI.Navigation.LowLevel` (`NavWorld`, `NavQueryBuffer`). Dispose each
`NavWorld` handle.

**Sources:** AI Navigation 2.0.17 docs and sources, `UpgradeGuideUnity67.html`
