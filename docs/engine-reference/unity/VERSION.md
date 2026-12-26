# Unity Engine — Version Reference

| Field | Value |
|-------|-------|
| **Engine Version** | Unity 6.7 LTS |
| **Installed at pin time** | 6000.7.1f1 (matches `ProjectSettings/ProjectVersion.txt`) |
| **Release Date** | 6000.7.0f1 on Dec 9, 2026; 6000.7.1f1 on Dec 17, 2026 |
| **Last Docs Verified** | 2026-12-27 |
| **C# version** | C# 9.0 (.NET Standard 2.1 profile) |
| **Render pipeline** | URP 17.7.0 |

If `ProjectSettings/ProjectVersion.txt` no longer says `6000.7`, treat this
directory as out of date and check claims again before relying on them.

## Knowledge Gap Warning

Training data may stop well before Unity 6.7. APIs that were valid in 2022 LTS or
even 6.3 LTS now fail to compile. Check `deprecated-apis.md` and
`breaking-changes.md` before suggesting engine code.

## Where to check something locally

The best source is the installed editor, not memory:

- Offline manual and script reference:
  `<Editor>/Data/Documentation/en/Manual` and `.../en/ScriptReference`
- Sources of installed packages: `Library/PackageCache/`
- Sources of packages shipped with the editor:
  `<Editor>/Data/Resources/PackageManager/BuiltInPackages` (core packages) and
  `.../PackageManager/Editor/*.tgz` (others)

`<Editor>` is usually `C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor`.

## Settings of this project that affect code

- **Input:** `activeInputHandler: 1` — Input System package only. The legacy
  `Input` class compiles without a warning but throws at runtime.
- **Enter Play mode:** domain reload is **off** (also Unity's default). Static
  fields and static event subscribers survive between Play sessions, so they must
  be reset. See "Static state" in `current-best-practices.md`.
- **Android:** min API 26, IL2CPP, ARM64. **iOS:** 16.0.

## Packages

Installed in this project: Input System 6.7.0, URP / Shader Graph 17.7.0,
uGUI 2.7.0 (includes TextMesh Pro), Test Framework, AI Assistant, Inference 2.6.1.
Burst, Collections and Mathematics are present as dependencies.

**Not installed** (add them before writing code that uses them): Addressables,
Entities, Entities Graphics, AI Navigation, Cinemachine, Timeline,
Animation Rigging, Netcode for GameObjects, VFX Graph, Splines.

`Packages/manifest.json` is the authority; this list was correct on 2026-12-27.

## Release timeline since 6.3 LTS

| Version | Key changes |
|---------|-------------|
| 6.4 | URP Compatibility Mode removed; Entities becomes a core package; Project Auditor built in |
| 6.5 | `InstanceID` replaced by 8-byte `EntityId`; `Entities.ForEach` and `IAspect` removed; Built-In Render Pipeline deprecated; Android min API 26 |
| 6.6 | UXML Factory/Traits removed; dynamic batching removed; `DEVELOPMENT_BUILD` deprecated; Cinemachine 3 becomes a core package; `Dictionary` serialization; Android needs GLES 3.1 |
| 6.7 LTS | Managed ECS components removed; baked occlusion culling and Enlighten Realtime GI deprecated; Netcode for GameObjects 3; theme style sheets override built-in styles |

## Origin and verification

Adapted from https://github.com/Donchitos/Claude-Code-Game-Studios (MIT, see
`LICENSE` in this directory), which targeted Unity 6.3. The agents in
`.claude/agents/unity-*.md` come from the same source.

Checked on 2026-12-27 against the offline 6000.7 documentation and by compiling
against the 6000.7.1f1 assemblies. Entities and Netcode examples were checked
against package sources and docs only, not compiled.

- https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67
- https://docs.unity.com/en-us/engine/6000.7/manual/upgrade-guides
