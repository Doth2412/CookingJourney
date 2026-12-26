# Unity 6.7 — Networking

**Last verified:** 2026-12-27 against Netcode for GameObjects 3.2.1 sources.
Examples were **not compiled**.
**Not installed in this project.** Needs `com.unity.netcode.gameobjects`.

## Version 3 changes

- Requires Unity 6.7 or later.
- Installs Netcode for Entities as a dependency and creates a `NetcodeConfig` asset.
- `NetworkTime` and `NetworkTimeSystem` moved to `Unity.Netcode.GameObjects.Timing`.
- `RequireOwnership` on RPCs no longer compiles. Use `InvokePermission`.
- `[Rpc(SendTo...)]` is the recommended attribute. `[ServerRpc]` and `[ClientRpc]`
  still exist.

## Start a session

```csharp
NetworkManager.Singleton.StartHost();   // server and client
NetworkManager.Singleton.StartServer(); // server only
NetworkManager.Singleton.StartClient(); // client only
```

Networked prefabs need a `NetworkObject` on the root and must be in the
NetworkManager's prefab list.

## State and RPCs

The server owns the state. Clients send requests, and the server validates them.

```csharp
using Unity.Netcode;
using UnityEngine;

public class Stove : NetworkBehaviour {
    // Server writes, everyone reads (default)
    readonly NetworkVariable<float> progress = new NetworkVariable<float>();

    public override void OnNetworkSpawn() => progress.OnValueChanged += OnProgressChanged;
    public override void OnNetworkDespawn() => progress.OnValueChanged -= OnProgressChanged;

    void OnProgressChanged(float previous, float current) { /* update visuals */ }

    // Any client may call this
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void AddIngredientRpc(int ingredientId, RpcParams rpcParams = default) {
        ulong sender = rpcParams.Receive.SenderClientId; // trust this, not a parameter
        // validate, then change progress.Value
    }

    [Rpc(SendTo.ClientsAndHost)]
    void PlayDoneEffectRpc() { }
}
```

- RPC method names must end in `Rpc`.
- Pass objects as `NetworkObjectReference`, not `GameObject`.
- Read input with the Input System, only when `IsOwner` is true.
- Use `NetworkVariable` for state that late joiners need, RPCs for one-off events.

## Testing

Use Multiplayer Play Mode for several local players. Network Simulator is in the
Multiplayer Tools package.

**Sources:** Netcode for GameObjects 3.2.1 docs and sources, `UpgradeGuideUnity67.html`
