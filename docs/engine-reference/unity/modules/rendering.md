# Unity 6.7 — Rendering

**Last verified:** 2026-12-27 against URP 17.7.0

This project uses URP. Its assets are in `Assets/Settings/` (`PC_RPAsset`,
`Mobile_RPAsset` and their renderers). The active asset is set in
`Project Settings > Graphics` and per quality level in `Project Settings > Quality`.

## Changes to know

- **RenderGraph is the only path.** Compatibility Mode is gone, so `Execute()`
  overrides do not compile.
- **Dynamic batching is removed.**
- **Baked occlusion culling is deprecated**, and hidden in new projects.
- **Enlighten Realtime GI is deprecated.** URP's replacement is Surface Cache GI.
- **The Built-In Render Pipeline is deprecated.**

## Custom render pass

```csharp
public class TintFeature : ScriptableRendererFeature {
    class TintPass : ScriptableRenderPass {
        class PassData { }
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) {
            var resources = frameData.Get<UniversalResourceData>();
            using (var builder = renderGraph.AddRasterRenderPass<PassData>("Tint", out var passData)) {
                builder.SetRenderAttachment(resources.activeColorTexture, 0);
                builder.SetRenderFunc(static (PassData data, RasterGraphContext context) => { });
            }
        }
    }

    TintPass pass;
    public override void Create() =>
        pass = new TintPass { renderPassEvent = RenderPassEvent.AfterRenderingOpaques };
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData data) =>
        renderer.EnqueuePass(pass);
}
```

A pass cannot read and write the same texture. For a fullscreen effect, try the
built-in **Full Screen Pass Renderer Feature** with a Shader Graph first.
Inspect passes in `Window > Analysis > Render Graph Viewer`.

## Shaders

Prefer Shader Graph. In HLSL, put every material property in the
`UnityPerMaterial` buffer, or the SRP Batcher cannot batch the shader:

```hlsl
Shader "Custom/URPUnlitColor" {
    Properties { _BaseColor ("Base Color", Color) = (1,1,1,1) }
    SubShader {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; };

            Varyings vert(Attributes input) {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                return output;
            }
            half4 frag(Varyings input) : SV_Target { return _BaseColor; }
            ENDHLSL
        }
    }
}
```

## Post-processing

Effects are Volume overrides. Color work is split into `ColorAdjustments`,
`Tonemapping`, `ColorLookup` and others. `ColorGrading` belongs to the old stack.

```csharp
public class GlowControl : MonoBehaviour {
    [SerializeField] Volume volume;
    public void SetGlow(float value) {
        if (volume.profile.TryGet<Bloom>(out var bloom)) bloom.intensity.Override(value);
    }
}
```

`volume.profile` creates a copy for this Volume. `volume.sharedProfile` edits the asset.

## Reducing draw call cost

1. **SRP Batcher:** on by default. Share shader variants between materials.
   `MaterialPropertyBlock` breaks it.
2. **GPU Resident Drawer:** for many static-like meshes. Needs Forward+ or
   Deferred+, compute shaders (not OpenGL ES), and
   `Graphics > BatchRendererGroup Variants = Keep All`. Then set **GPU Resident
   Drawer = Instanced Drawing** in the URP asset. Build times increase. It also
   enables GPU occlusion culling.
3. **Static batching:** for scenery that never moves.
4. `Graphics.RenderMeshInstanced` for objects drawn from code.

Measure with `Window > Analysis > Frame Debugger` and the Profiler before changing
settings.

**Sources:** offline manual, `urp/gpu-resident-drawer.html`, `OcclusionCulling.html`,
`UpgradeGuideUnity64.html` to `UpgradeGuideUnity67.html`
