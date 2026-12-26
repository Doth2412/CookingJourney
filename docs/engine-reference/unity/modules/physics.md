# Unity 6.7 — Physics

**Last verified:** 2026-12-27 against 6000.7.1f1

## Renamed APIs

| Old | New |
|-----|-----|
| `rb.velocity` | `rb.linearVelocity` |
| `rb.drag` / `rb.angularDrag` | `rb.linearDamping` / `rb.angularDamping` |
| `PhysicMaterial` | `PhysicsMaterial` (old name does not compile) |
| `Physics.autoSimulation` | `Physics.simulationMode` |

`Physics.defaultSolverIterations` is 6, also in this project.

## Rigidbody

```csharp
public class Thrown : MonoBehaviour {
    Rigidbody rb;
    void Awake() => rb = GetComponent<Rigidbody>();
    public void Launch(Vector3 impulse) => rb.AddForce(impulse, ForceMode.Impulse);
    public void Stop() { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
}
```

- Change physics state in `FixedUpdate`.
- Setting `linearVelocity` is valid, for example for character movement. Setting it
  every step overrides forces.
- Use `CollisionDetectionMode.ContinuousDynamic` only for fast, small objects.
- Move kinematic bodies with `MovePosition`, not `transform.position`.

## Queries

```csharp
public class Interactor : MonoBehaviour {
    [SerializeField] LayerMask interactable;
    readonly Collider[] nearby = new Collider[16];

    public bool TryGetTarget(out RaycastHit hit) =>
        Physics.Raycast(transform.position, transform.forward, out hit, 2f, interactable);

    public int CountNearby() =>
        Physics.OverlapSphereNonAlloc(transform.position, 1.5f, nearby, interactable);
}
```

`NonAlloc` versions reuse a buffer. If the result equals the buffer size, some hits
may be missing. Use layer masks and the layer collision matrix to reduce work.

## Collision events

```csharp
public class Impact : MonoBehaviour {
    void OnCollisionEnter(Collision collision) {
        ContactPoint contact = collision.GetContact(0); // no array allocation
        Debug.DrawRay(contact.point, contact.normal, Color.red, 1f);
    }
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Pickup")) Destroy(other.gameObject);
    }
}
```

This project reuses collision callback objects. Do not keep a `Collision` after the
callback returns.

## CharacterController

Call `Move` once per frame with horizontal movement and gravity combined. Two calls
make `isGrounded` unreliable.

## Colliders

Prefer box, sphere and capsule, or several of them together. A non-convex mesh
collider cannot be used on a non-kinematic Rigidbody.

## Debugging

`Window > Analysis > Physics Debugger`

2D games can also use the newer Physics Core 2D API (`Unity.U2D.Physics`).

**Sources:** offline script reference for `Physics` and `Rigidbody`; compile checks
