using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace CookingJourney.Editor
{
    /// <summary>Imports everything from ArtSource the same way: one shared material, no extras.</summary>
    public sealed class ModelImportRules : AssetPostprocessor
    {
        public const string Folder = KitchenAssets.Root + "/Models/";
        public const string PalettePath = KitchenAssets.Root + "/Materials/Palette.mat";

        private bool IsOurs => assetPath.StartsWith(Folder);

        public override uint GetVersion() => 3;

        private void OnPreprocessModel()
        {
            if (!IsOurs) return;
            var importer = (ModelImporter)assetImporter;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importBlendShapes = false;
            importer.importTangents = ModelImporterTangents.None;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            var palette = AssetDatabase.LoadAssetAtPath<Material>(PalettePath);
            if (palette != null) importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "Palette"), palette);
        }

        private void OnPreprocessTexture()
        {
            if (!IsOurs) return;
            var importer = (TextureImporter)assetImporter;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = false;
        }

        /// <summary>The sun shines through walls and ceilings, so rooms stay bright without baked light.</summary>
        private void OnPostprocessModel(GameObject model)
        {
            if (!IsOurs) return;
            foreach (MeshRenderer renderer in model.GetComponentsInChildren<MeshRenderer>())
            {
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                bool isShell = renderer.name == "Room" || renderer.name == "Ceiling" || renderer.name == "Outside";
                if (isShell) renderer.shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }
}
