# Unity 6.7 — DOTS / Entities (ECS)

**Last verified:** 2026-12-27 against 6000.7.1f1
**Package:** `com.unity.entities` 6.7.0, a core package since 6.4. **Not installed in this project.**
**Checked against package sources and docs, not compiled.**

## Changes in 6.5 to 6.7

- `Entities.ForEach`, `Job.WithCode` and `IAspect` are removed.
- Components must be structs. Class components, `GetComponentObject`,
  `AddComponentObject` and `SystemAPI.ManagedAPI` no longer compile. Hold Unity
  objects in a `UnityObjectRef<T>` field.
- To reach a companion component such as a `Light`, use
  `EntityManager.GetCompanion<T>(entity)` on the main thread.
- An `EntityCommandBuffer` can be played back once. `PlaybackPolicy` is gone.
- Write groups and Journaling are deprecated.

---

## Overview

**DOTS (Data-Oriented Technology Stack)** is Unity's high-performance ECS (Entity Component System)
framework. It's designed for games with massive scale (1000s-10,000s of entities).

**Use DOTS for:**
- RTS games (1000s of units)
- Simulations (crowds, traffic, physics)
- Procedural content generation
- Performance-critical systems

**DON'T use DOTS for:**
- Small games (overhead not worth it)
- Gameplay requiring frequent structural changes
- Heavy use of UnityEngine APIs (MonoBehaviour is easier)

Tutorials for Entities 0.x, and for 1.x code using `Entities.ForEach` or aspects, no
longer apply. A small cooking game does not need ECS.

---

## Installation

### Install via Package Manager

1. `Window > Package Management > Package Manager`
2. Unity Registry > Search "Entities"
3. Install:
   - `Entities` (Burst, Collections and Mathematics are added as needed)
   - `Entities Graphics` to render entities

---

## Core Concepts

### 1. **Entity**
- Lightweight ID (index and version)
- No behavior, just an identifier

### 2. **Component**
- Data only (no methods)
- Struct implementing `IComponentData`

### 3. **System**
- Logic that operates on components
- Struct implementing `ISystem`

### 4. **Archetype**
- Unique combination of component types
- Entities with same components share archetype

---

## Basic ECS Pattern

### Define Component

```csharp
using Unity.Entities;
using Unity.Mathematics;

// ✅ Component: Data only, no methods
public struct Position : IComponentData {
    public float3 Value;
}

public struct Velocity : IComponentData {
    public float3 Value;
}
```

---

### Define System

```csharp
using Unity.Entities;
using Unity.Burst;

// ✅ System: Logic that processes entities
[BurstCompile]
public partial struct MovementSystem : ISystem {
    [BurstCompile]
    public void OnUpdate(ref SystemState state) {
        float deltaTime = SystemAPI.Time.DeltaTime;

        // Query all entities with Position + Velocity
        foreach (var (transform, velocity) in
            SystemAPI.Query<RefRW<Position>, RefRO<Velocity>>()) {

            transform.ValueRW.Value += velocity.ValueRO.Value * deltaTime;
        }
    }
}
```

---

### Create Entities

```csharp
using Unity.Entities;
using Unity.Mathematics;

public partial struct EntitySpawner : ISystem {
    public void OnCreate(ref SystemState state) { // once, not every frame
        var em = state.EntityManager;

        // Create entity
        Entity entity = em.CreateEntity();

        // Add components
        em.AddComponentData(entity, new Position { Value = float3.zero });
        em.AddComponentData(entity, new Velocity { Value = new float3(1, 0, 0) });
    }
}
```

---

## Hybrid ECS (MonoBehaviour + ECS)

### Baker (Convert GameObject to Entity)

```csharp
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class PlayerAuthoring : MonoBehaviour {
    public float speed;
}

public class PlayerBaker : Baker<PlayerAuthoring> {
    public override void Bake(PlayerAuthoring authoring) {
        var entity = GetEntity(TransformUsageFlags.Dynamic);

        AddComponent(entity, new Position { Value = GetComponent<Transform>(authoring).position });
        AddComponent(entity, new Velocity { Value = new float3(authoring.speed, 0, 0) });
    }
}
```

**How it works:**
1. Add `PlayerAuthoring` to GameObject in editor
2. Put the GameObject in a subscene. The Baker runs in the Editor, not at runtime
3. Entity has Position + Velocity components

---

## Queries

### Query All Entities with Components

```csharp
foreach (var (position, velocity) in
    SystemAPI.Query<RefRW<Position>, RefRO<Velocity>>()) {

    position.ValueRW.Value += velocity.ValueRO.Value * deltaTime;
}
```

---

### Query with Entity

```csharp
foreach (var (position, velocity, entity) in
    SystemAPI.Query<RefRW<Position>, RefRO<Velocity>>().WithEntityAccess()) {

    // Access entity ID
    Debug.Log($"Entity: {entity}");
}
```

---

### Query with Filters

```csharp
// Only entities with "Enemy" tag
foreach (var position in
    SystemAPI.Query<RefRW<Position>>().WithAll<EnemyTag>()) {
    // Process enemies only
}
```

---

## Jobs (Parallel Execution)

### IJobEntity (Parallel Foreach)

```csharp
using Unity.Entities;
using Unity.Burst;

[BurstCompile]
public partial struct MovementJob : IJobEntity {
    public float DeltaTime;

    // Execute runs in parallel for each entity
    void Execute(ref Position position, in Velocity velocity) {
        position.Value += velocity.Value * DeltaTime;
    }
}

[BurstCompile]
public partial struct MovementSystem : ISystem {
    public void OnUpdate(ref SystemState state) {
        var job = new MovementJob {
            DeltaTime = SystemAPI.Time.DeltaTime
        };
        job.ScheduleParallel(); // Parallel execution
    }
}
```

---

## Burst Compiler (Performance)

### Enable Burst

```csharp
using Unity.Burst;

[BurstCompile] // usually much faster than regular C#; measure it
public partial struct MySystem : ISystem {
    [BurstCompile]
    public void OnUpdate(ref SystemState state) {
        // Burst-compiled code
    }
}
```

**Burst Restrictions:**
- No managed references (classes, strings, etc.)
- Only blittable types (structs, primitives, Unity.Mathematics types)
- No exceptions

---

## Entity Command Buffers (Structural Changes)

### Deferred Structural Changes

```csharp
using Unity.Entities;
using Unity.Collections;

public partial struct SpawnSystem : ISystem {
    public void OnUpdate(ref SystemState state) {
        var ecb = new EntityCommandBuffer(Allocator.Temp);

        // Defer entity creation (don't modify during iteration)
        foreach (var spawner in SystemAPI.Query<Spawner>()) {
            Entity newEntity = ecb.CreateEntity();
            ecb.AddComponent(newEntity, new Position { Value = spawner.SpawnPos });
        }

        ecb.Playback(state.EntityManager); // Apply changes
        ecb.Dispose();
    }
}
```

---

## Dynamic Buffers (Array-Like Components)

### Define Dynamic Buffer

```csharp
public struct PathWaypoint : IBufferElementData {
    public float3 Position;
}
```

### Use Dynamic Buffer

```csharp
// Add buffer to entity
var waypoints = EntityManager.AddBuffer<PathWaypoint>(entity);
waypoints.Add(new PathWaypoint { Position = new float3(0, 0, 0) });
waypoints.Add(new PathWaypoint { Position = new float3(10, 0, 0) });

// Query buffer
foreach (var buffer in SystemAPI.Query<DynamicBuffer<PathWaypoint>>()) {
    foreach (var waypoint in buffer) {
        Debug.Log(waypoint.Position);
    }
}
```

---

## Tags (Zero-Size Components)

### Define Tag

```csharp
public struct EnemyTag : IComponentData { } // Empty component = tag
```

### Use Tag for Filtering

```csharp
// Only process entities with EnemyTag
foreach (var position in
    SystemAPI.Query<RefRW<Position>>().WithAll<EnemyTag>()) {
    // Enemy-specific logic
}
```

---

## System Ordering

### Explicit Ordering

```csharp
[UpdateBefore(typeof(MovementSystem))]
public partial struct InputSystem : ISystem { }

[UpdateAfter(typeof(MovementSystem))]
public partial struct RenderSystem : ISystem { }
```

---

## Performance Patterns

### Chunk Iteration (Maximum Performance)

```csharp
public void OnUpdate(ref SystemState state) {
    var query = SystemAPI.QueryBuilder().WithAll<Position, Velocity>().Build();

    float deltaTime = SystemAPI.Time.DeltaTime;
    var chunks = query.ToArchetypeChunkArray(Allocator.Temp);
    var positionType = state.GetComponentTypeHandle<Position>();
    var velocityType = state.GetComponentTypeHandle<Velocity>(true); // Read-only

    foreach (var chunk in chunks) {
        var positions = chunk.GetNativeArray(ref positionType);
        var velocities = chunk.GetNativeArray(ref velocityType);

        for (int i = 0; i < chunk.Count; i++) {
            positions[i] = new Position {
                Value = positions[i].Value + velocities[i].Value * deltaTime
            };
        }
    }

    chunks.Dispose();
}
```

---

## Migration from MonoBehaviour

```csharp
// ❌ OLD: MonoBehaviour (OOP)
public class Enemy : MonoBehaviour {
    public float speed;
    void Update() {
        transform.position += Vector3.forward * speed * Time.deltaTime;
    }
}

// ✅ NEW: DOTS (ECS)
public struct EnemyData : IComponentData {
    public float Speed;
}

[BurstCompile]
public partial struct EnemyMovementSystem : ISystem {
    public void OnUpdate(ref SystemState state) {
        float dt = SystemAPI.Time.DeltaTime;
        foreach (var (transform, enemy) in
            SystemAPI.Query<RefRW<LocalTransform>, RefRO<EnemyData>>()) {
            transform.ValueRW.Position += new float3(0, 0, enemy.ValueRO.Speed * dt);
        }
    }
}
```

---

## Debugging

- Entities appear in the standard Hierarchy window. The separate Entities Hierarchy
  window is deprecated.
- `Window > Analysis > Profiler`, Entities modules: structural changes and archetype
  memory

---

## Sources
- https://docs.unity3d.com/Packages/com.unity.entities@6.7/manual/index.html
- https://docs.unity3d.com/Packages/com.unity.burst@2.0/manual/index.html
- https://learn.unity.com/tutorial/entity-component-system
