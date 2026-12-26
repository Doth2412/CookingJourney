# Unity 6.7 LTS — Deprecated APIs

**Last verified:** 2026-12-27 by compiling against 6000.7.1f1

**Error** = does not compile. **Warning** = compiles, avoid in new code.
**Style** = not deprecated by Unity; a recommendation only.

## Core

| Don't use | Use | Status |
|-----------|-----|--------|
| `GetInstanceID()` | `GetEntityId()` | Error |
| `FindObjectOfType<T>()` | `FindAnyObjectByType<T>()` | Warning |
| `FindFirstObjectByType<T>()` | `FindAnyObjectByType<T>()` | Warning |
| `FindObjectsOfType<T>()` | `FindObjectsByType<T>()` | Warning |
| `FindObjectsByType<T>(FindObjectsSortMode)` | `FindObjectsByType<T>()` | Warning |
| `Application.LoadLevel()` | `SceneManager.LoadScene()` | Warning |
| `WWW` | `UnityWebRequest` | Warning |
| `#if DEVELOPMENT_BUILD` (checks) | `#if UNITY_ENABLE_CHECKS` | Warning, removed in 6.8 |
| `#if DEVELOPMENT_BUILD` (logging, profiling) | `#if UNITY_INCLUDE_INSTRUMENTATION` | Warning, removed in 6.8 |
| `#if UNITY_64` | `IntPtr.Size == 8` at runtime | Warning, removed in 6.8 |

To ask "is this a development player?", use `Debug.isDebugBuild`.

## Input

| Don't use | Use | Status |
|-----------|-----|--------|
| `Input.GetKeyDown()`, `Input.GetAxis()` and the rest of `Input` | Input System actions | No compiler warning, but **throws at runtime in this project** |

## Physics

| Don't use | Use | Status |
|-----------|-----|--------|
| `PhysicMaterial` | `PhysicsMaterial` | Error |
| `Rigidbody.velocity` | `Rigidbody.linearVelocity` | Warning |
| `Rigidbody.drag` / `angularDrag` | `linearDamping` / `angularDamping` | Warning |
| `Physics.autoSimulation` | `Physics.simulationMode` | Warning |
| `Physics.autoSyncTransforms` | `Physics.SyncTransforms()` when needed | Warning |
| `Physics.RaycastAll()` in hot paths | `Physics.RaycastNonAlloc()` | Style |

## Rendering

| Don't use | Use | Status |
|-----------|-----|--------|
| `ScriptableRenderPass.Execute()` | `RecordRenderGraph()` | Error |
| `renderer.cameraColorTargetHandle` | `UniversalResourceData.activeColorTexture` | Error |
| `ColorGrading` (old post-processing stack) | `ColorAdjustments`, `Tonemapping`, `ColorLookup` | Error |
| `GraphicsSettings.renderPipelineAsset` | `GraphicsSettings.defaultRenderPipeline` | Warning |
| `Camera.SetReplacementShader()` | Render pass with `overrideShader` | Warning |
| `OnPreRender()` / `OnPostRender()` | `RenderPipelineManager` events | Not called in URP |

## UI

| Don't use | Use | Status |
|-----------|-----|--------|
| `UxmlFactory` / `UxmlTraits` | `[UxmlElement]` / `[UxmlAttribute]` | Error |
| `TMP_Text.enableWordWrapping` | `textWrappingMode` | Error |
| `VisualElement.transform` | `style.translate` / `rotate` / `scale` | Warning |
| `ListView.itemHeight` | `fixedItemHeight` | Warning |
| `UnityEngine.UI.Text` | `TextMeshProUGUI` or UI Toolkit `Label` | Style |

## Navigation

| Don't use | Use | Status |
|-----------|-----|--------|
| `OffMeshLink` | `NavMeshLink` (AI Navigation package) | Warning |
| `UnityEngine.Experimental.AI` | `Unity.AI.Navigation.LowLevel` | Warning |

## Entities, Netcode, Cinemachine

| Don't use | Use | Status |
|-----------|-----|--------|
| `Entities.ForEach`, `IAspect` | `SystemAPI.Query`, `IJobEntity` | Error |
| Class `IComponentData` | Struct with `UnityObjectRef<T>` | Error |
| `[ServerRpc]` / `[ClientRpc]` | `[Rpc(SendTo.Server)]` / `[Rpc(SendTo.ClientsAndHost)]` | Style: `[Rpc]` is recommended |
| `RequireOwnership = false` | `InvokePermission = RpcInvokePermission.Everyone` | Error |
| `CinemachineVirtualCamera` | `CinemachineCamera` | Warning |

## Assets and animation

| Don't use | Use | Status |
|-----------|-----|--------|
| `Resources.Load()` | Direct references, or Addressables when content is large | Style |
| `Animation` component | `Animator` | Style: legacy |
