# Unity 6.7 LTS — Breaking Changes

**Last verified:** 2026-12-27 against 6000.7.1f1

What stops working when code or habits come from an older version.

## Compile errors

| Area | Fails in 6.7 | Use | Since |
|------|--------------|-----|-------|
| Objects | `GetInstanceID()`, storing ids as `int` | `GetEntityId()`, `EntityId` (8 bytes, never cast to `int`) | 6.5 |
| URP | `ScriptableRenderPass.Execute(...)` override | `RecordRenderGraph(...)` | 6.4 |
| URP | `renderer.cameraColorTargetHandle` | `frameData.Get<UniversalResourceData>().activeColorTexture` | 6.4 |
| UI Toolkit | `UxmlFactory`, `UxmlTraits` | `[UxmlElement]` on a `partial` class, `[UxmlAttribute]` | 6.6 |
| Physics | `PhysicMaterial` | `PhysicsMaterial` | 6.x |
| TextMesh Pro | `enableWordWrapping` | `textWrappingMode` | 6.x |
| Audio | `AudioClip.isReadyToPlay`, `AudioSettings.SetDSPBufferSize` | `loadState`, `AudioSettings.Reset` | 6.7 |
| Playables | `SetDelay`, `GetDelay` | A custom `PlayableBehaviour` that handles the delay | 6.7 |
| Entities | `Entities.ForEach`, `Job.WithCode`, `IAspect` | `SystemAPI.Query`, `IJobEntity`, `IJob` | 6.5 |
| Entities | Class `IComponentData`, `GetComponentObject`, `SystemAPI.ManagedAPI` | Struct components with `UnityObjectRef<T>` | 6.7 |
| Entities | `EntityCommandBuffer` with `PlaybackPolicy` | One buffer, one playback | 6.7 |
| Netcode | `RequireOwnership` on RPCs | `InvokePermission` | 3.x |

## Behavior changes

- **Play mode without domain reload.** The default, and this project's setting.
  Static state persists between Play sessions unless it is reset.
- **Theme style sheets (6.7).** TSS selectors now override Unity's built-in UI
  Toolkit styles regardless of specificity.
- **`OnDisable` (6.4).** Now called correctly on descendants when a GameObject is
  destroyed. Remove any workaround that called it by hand.
- **Batching (6.6).** Dynamic batching is gone. Use the SRP Batcher, GPU Resident
  Drawer, GPU instancing or static batching.
- **Editor log (6.5).** Written to `Logs/Editor.log` inside the project.
- **Diagnostics (6.7).** Projects linked to Unity Cloud collect diagnostic data by
  default. Set it per build profile.
- **Package policy (6.7).** Unity creates `ProjectSettings/PackageManager.policy`
  and says to commit it.

## Deprecated, still works

- Built-In Render Pipeline: supported through the 6.7 LTS lifecycle.
- Baked occlusion culling: its window is hidden in projects created in 6.7. Use
  GPU occlusion culling with the GPU Resident Drawer.
- Enlighten Realtime GI (URP replacement: Surface Cache GI) and the Progressive
  CPU Lightmapper.
- `DEVELOPMENT_BUILD` and `UNITY_64`: removed in 6.8. See `deprecated-apis.md`.
- Entities Hierarchy window: use the standard Hierarchy window.

## Not deprecated (common mistakes)

- **uGUI** and the **built-in Particle System** are both supported.
- **WebGL2** is still the default web graphics API. WebGPU left experimental
  status but must be enabled.
- **`Physics.defaultSolverIterations`** is still 6.

## Platform minimums

Android 8.0 (API 26) with OpenGL ES 3.1 or Vulkan; no x86-64. iOS and tvOS 16.

**Sources:** offline manual, `UpgradeGuideUnity64.html` to `UpgradeGuideUnity67.html`,
`system-requirements.html`, `WebGPU-enable.html`
