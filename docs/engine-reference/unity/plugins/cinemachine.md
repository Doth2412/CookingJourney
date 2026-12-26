# Unity 6.7 — Cinemachine

**Last verified:** 2026-12-27 against 6000.7.1f1
**Package:** `com.unity.cinemachine` 6.7.0, a core package since 6.6. **Not installed in this project.**

The API is the Cinemachine 3 API. Version 2 projects are upgraded automatically.

---

## Overview

**Cinemachine** is Unity's virtual camera system that enables professional, dynamic camera
behavior without manual scripting. It's the industry standard for Unity camera work.

**Use Cinemachine for:**
- 3rd person follow cameras
- Cutscenes and cinematics
- Camera blending and transitions
- Dynamic camera framing
- Screen shake and camera effects

Cinemachine 3 is a rewrite of 2.x. The old classes still compile with warnings.

---

## Installation

### Install via Package Manager

1. `Window > Package Management > Package Manager`
2. Unity Registry > Search "Cinemachine"
3. Install `Cinemachine`

---

## Core Concepts

### 1. **Virtual Cameras**
- Define camera behavior (position, rotation, lens)
- Multiple virtual cameras can exist; only one is "live" at a time

### 2. **Cinemachine Brain**
- Component on main Camera
- Blends between virtual cameras
- Applies virtual camera settings to Unity Camera

### 3. **Priorities**
- Virtual cameras have priority values
- Highest priority camera is active
- Blends smoothly when priority changes

---

## Basic Setup

### 1. Add Cinemachine Brain to Main Camera

```csharp
// Automatically added when creating first virtual camera
// Or manually: Add Component > Cinemachine Brain
```

### 2. Create Virtual Camera

`GameObject > Cinemachine > Cinemachine Camera`

This creates a **CinemachineCamera** GameObject with default settings.

---

## Virtual Camera Components

### CinemachineCamera

```csharp
using Unity.Cinemachine;

public class CameraController : MonoBehaviour {
    public CinemachineCamera virtualCamera;
    public Transform playerTransform;

    void Start() {
        // Set priority (higher = active)
        virtualCamera.Priority = 10;

        // Set follow target
        virtualCamera.Follow = playerTransform;

        // Set look-at target
        virtualCamera.LookAt = playerTransform;
    }
}
```

---

## Position and Rotation Behaviors

In version 3 these are separate components on the CinemachineCamera GameObject.
Add them with **Position Control** and **Rotation Control** in the Inspector.

| Goal | Component | Old name |
|------|-----------|----------|
| Fixed offset, for example top-down kitchen | `CinemachineFollow` | Transposer |
| Orbit around the target | `CinemachineOrbitalFollow` | Orbital Transposer, FreeLook |
| Over the shoulder | `CinemachineThirdPersonFollow` | 3rd Person Follow |
| Keep the target at a screen position (2D) | `CinemachinePositionComposer` | Framing Transposer |
| Exact target position | `CinemachineHardLockToTarget` | Hard Lock |
| Move along a spline | `CinemachineSplineDolly` | Tracked Dolly |
| Aim at the target with dead zone | `CinemachineRotationComposer` | Composer |
| Always center the target | `CinemachineHardLookAt` | Hard Look At |
| Player-controlled pan and tilt | `CinemachinePanTilt` | POV |
| Match the target rotation | `CinemachineRotateWithFollowTarget` | Same As Follow Target |

Player input needs a `CinemachineInputAxisController` on the camera.

---

## Blending Between Cameras

### Priority-Based Blending

```csharp
public CinemachineCamera normalCamera; // Priority: 10
public CinemachineCamera aimCamera;    // Priority: 5

void StartAiming() {
    // Set aim camera to higher priority
    aimCamera.Priority = 15; // Now active
    // Brain automatically blends from normalCamera to aimCamera
}

void StopAiming() {
    aimCamera.Priority = 5; // Back to normal
}
```

### Custom Blend Times

```csharp
// Create Custom Blends Asset:
// Assets > Create > Cinemachine > BlenderSettings

// In Cinemachine Brain:
// - Custom Blends = your asset
// - Configure blend times per camera pair
```

---

## Camera Shake

### Impulse Source (Trigger Shake)

```csharp
using Unity.Cinemachine;

public class ExplosionShake : MonoBehaviour {
    public CinemachineImpulseSource impulseSource;

    void Explode() {
        // Trigger camera shake
        impulseSource.GenerateImpulse();
    }
}
```

### Impulse Listener (Receive Shake)

```csharp
// Add to CinemachineCamera:
// Add Component > CinemachineImpulseListener

// Impulse listener automatically receives shake from nearby Impulse Sources
```

---

## FreeLook Camera

`GameObject > Cinemachine > Targeted Cameras > FreeLook Camera`

This is a normal CinemachineCamera with `CinemachineOrbitalFollow`,
`CinemachineRotationComposer` and an input controller. `CinemachineFreeLook` from
version 2 is deprecated.

---

## State-Driven Camera

### Cinemachine State-Driven Camera

```csharp
// GameObject > Cinemachine > State-Driven Camera

// Configure:
// - Animated Target: Character with Animator
// - Layer: Animator layer to track
// - State: Assign camera per animation state (Idle, Run, Jump, etc.)

// Camera automatically switches based on animation state
```

---

## Dolly on a Spline

`GameObject > Cinemachine > Dolly Camera with Spline`, then animate
`CinemachineSplineDolly.CameraPosition` from Timeline or a script.

---

## Common Patterns

### Third-Person Follow Camera

```csharp
// CinemachineCamera
// - Follow: Player Transform
// - Position Control: Third Person Follow (shoulder offset, distance: 5)
// - Rotation Control: Rotation Composer
```

---

### Aiming Camera (Zoom In)

```csharp
// Normal Camera (Priority 10):
//   - Distance: 5.0

// Aim Camera (Priority 5):
//   - Distance: 2.0
//   - FOV: Narrower

// Script:
void StartAiming() {
    aimCamera.Priority = 15; // Blend to aim camera
}
```

---

### Cutscene Camera Sequence

```csharp
// Use Timeline:
// 1. Create Timeline (Assets > Create > Timeline)
// 2. Add Cinemachine Track
// 3. Add virtual cameras as clips
// 4. Timeline automatically blends between cameras
```

---

## Migration from Cinemachine 2.x

- Namespace `Cinemachine` is now `Unity.Cinemachine`.
- `CinemachineVirtualCamera` is now `CinemachineCamera`.
- Fields lost the `m_` prefix: `m_Lens` is `Lens`.
- Get behaviors with `GetComponent<CinemachineFollow>()`, not
  `GetCinemachineComponent<CinemachineTransposer>()`.

---

## Performance Tips

- Limit active virtual cameras (only activate when needed)
- Use lower-priority cameras instead of destroying/creating
- Disable virtual cameras when far from player

---

## Debugging

Turn on **Show Debug Text** on the Cinemachine Brain to see the live camera and
blend. Use **Solo** on a CinemachineCamera to preview it.

---

## Sources
- https://docs.unity3d.com/Packages/com.unity.cinemachine@6.7/manual/index.html
- https://learn.unity.com/tutorial/cinemachine
