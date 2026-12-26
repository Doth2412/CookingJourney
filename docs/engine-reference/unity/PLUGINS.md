# Unity 6.7 LTS — Packages

**Last verified:** 2026-12-27. Versions are the ones shipped with 6000.7.1f1.

Check `Packages/manifest.json` before using a package. Install through
`Window > Package Management > Package Manager`. This project's package policy
accepts only trusted sources by default.

## Installed

| Package | Version | Notes |
|---------|---------|-------|
| `com.unity.inputsystem` | 6.7.0 | [modules/input.md](modules/input.md) |
| `com.unity.render-pipelines.universal` | 17.7.0 | [modules/rendering.md](modules/rendering.md) |
| `com.unity.shadergraph` | 17.7.0 | Comes with URP |
| `com.unity.ugui` | 2.7.0 | Includes TextMesh Pro |
| `com.unity.ai.assistant` | 2.23.0-pre.2 | Pre-release |
| `com.unity.ai.inference` | 2.6.1 | Runs neural networks; formerly Sentis |

UI Toolkit is built into the engine: [modules/ui.md](modules/ui.md).

## Available, not installed

| Need | Package | Version | Docs |
|------|---------|---------|------|
| Smart cameras | `com.unity.cinemachine` | 6.7.0 | [plugins/cinemachine.md](plugins/cinemachine.md) |
| Customer or NPC pathfinding | `com.unity.ai.navigation` | 2.0.17 | [modules/navigation.md](modules/navigation.md) |
| Async or downloadable content | `com.unity.addressables` | 4.2.0 | [plugins/addressables.md](plugins/addressables.md) |
| Thousands of entities | `com.unity.entities` | 6.7.0 | [plugins/dots-entities.md](plugins/dots-entities.md) |
| Multiplayer | `com.unity.netcode.gameobjects` | 3.2.1 | [modules/networking.md](modules/networking.md) |
| Cutscenes | `com.unity.timeline` | 6.7.0 | [modules/animation.md](modules/animation.md) |
| Runtime IK | `com.unity.animation.rigging` | 6.7.0 | [modules/animation.md](modules/animation.md) |
| Large GPU effects | `com.unity.visualeffectgraph` | 17.7.0 | Needs compute shaders |
| Level blockout | `com.unity.probuilder` | 6.1.4 | |
| Paths and curves | `com.unity.splines` | 2.9.2 | |
| Languages | `com.unity.localization` | 2.0.0 | |
| Memory analysis | `com.unity.memoryprofiler` | 1.2.1 | |
| Video capture | `com.unity.recorder` | 5.1.8 | |

The built-in Particle System is supported and is the simpler choice for small
effects such as steam, sparks and splashes.

For anything not listed, read the package's own documentation for the installed
version, and say so if a claim could not be checked.
