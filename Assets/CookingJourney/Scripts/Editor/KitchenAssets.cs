using System.Collections.Generic;
using CookingJourney.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace CookingJourney.Editor
{
    /// <summary>Creates or updates the assets that the grey-box kitchen needs.</summary>
    public sealed class KitchenAssets
    {
        public const string Root = "Assets/CookingJourney";

        private readonly Dictionary<string, Material> materials = new Dictionary<string, Material>();

        public FoodLook FoodLook { get; }
        public PanelSettings PanelSettings { get; }
        public VisualTreeAsset GameUi { get; } = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{Root}/UI/Game.uxml");
        public Material Smoke { get; }

        public KitchenAssets()
        {
            CreateFolder("Materials");
            CreateFolder("Data");
            CreateFolder("Prefabs");
            CreateFolder("Scenes");
            Smoke = LoadOrCreateMaterial("Smoke", "Universal Render Pipeline/Particles/Unlit", Color.white);
            FoodLook = CreateFoodLook();
            PanelSettings = CreatePanelSettings();
        }

        public Material Material(string name, string hexColor)
        {
            if (materials.TryGetValue(name, out Material material)) return material;
            return materials[name] = LoadOrCreateMaterial(name, "Universal Render Pipeline/Lit", ParseColor(hexColor));
        }

        public static Color ParseColor(string hexColor)
        {
            ColorUtility.TryParseHtmlString(hexColor, out Color color);
            return color;
        }

        private FoodLook CreateFoodLook()
        {
            var entries = new (string id, PrimitiveType shape, Vector3 size, string color)[]
            {
                ("bun", PrimitiveType.Cylinder, new Vector3(0.2f, 0.06f, 0.2f), "#E0A050"),
                ("patty", PrimitiveType.Cylinder, new Vector3(0.21f, 0.045f, 0.21f), "#D2423C"),
                ("cheese", PrimitiveType.Cube, new Vector3(0.2f, 0.014f, 0.2f), "#FFC928"),
                ("lettuce", PrimitiveType.Cylinder, new Vector3(0.24f, 0.018f, 0.24f), "#6CBF3C"),
                ("tomato", PrimitiveType.Cylinder, new Vector3(0.18f, 0.022f, 0.18f), "#F0503C"),
                ("fries", PrimitiveType.Cube, new Vector3(0.13f, 0.16f, 0.08f), "#F6E3A0"),
                ("soda", PrimitiveType.Cylinder, new Vector3(0.09f, 0.18f, 0.09f), "#7FD0F0"),
                ("bacon", PrimitiveType.Cube, new Vector3(0.24f, 0.012f, 0.1f), "#B5402F"),
                ("sausage", PrimitiveType.Cube, new Vector3(0.26f, 0.05f, 0.06f), "#D8705A"),
                ("shake", PrimitiveType.Cylinder, new Vector3(0.1f, 0.2f, 0.1f), "#F7B7D0"),
                ("glow", PrimitiveType.Cylinder, new Vector3(0.2f, 0.016f, 0.2f), "#7CFF3A"),
                ("long-fries", PrimitiveType.Cube, new Vector3(0.07f, 0.55f, 0.07f), "#FFE27A"),
                ("mystery", PrimitiveType.Sphere, new Vector3(0.17f, 0.07f, 0.17f), "#8A4FD0"),
                ("antigrav", PrimitiveType.Cube, new Vector3(0.2f, 0.02f, 0.2f), "#6FE8FF"),
                ("cosmic-fries", PrimitiveType.Cube, new Vector3(0.13f, 0.18f, 0.08f), "#B58CFF"),
                ("black-hole", PrimitiveType.Sphere, new Vector3(0.15f, 0.08f, 0.15f), "#15101F")
            };
            return LoadOrCreate<FoodLook>("Data/FoodLook.asset")
                .Set("material", Material("Food", "#FFFFFF"))
                .SetArray("entries", entries, (element, entry) =>
                {
                    element.FindPropertyRelative("ingredientId").stringValue = entry.id;
                    element.FindPropertyRelative("shape").intValue = (int)entry.shape;
                    element.FindPropertyRelative("size").vector3Value = entry.size;
                    element.FindPropertyRelative("color").colorValue = ParseColor(entry.color);
                });
        }

        private static PanelSettings CreatePanelSettings()
        {
            var settings = LoadOrCreate<PanelSettings>("Data/GamePanel.asset");
            settings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>($"{Root}/UI/Game.tss");
            settings.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            settings.referenceResolution = new Vector2Int(1920, 1080);
            settings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            settings.match = 0.5f;
            EditorUtility.SetDirty(settings);
            return settings;
        }

        private static Material LoadOrCreateMaterial(string name, string shader, Color color)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find(shader));
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.15f);
            return material;
        }

        private static T LoadOrCreate<T>(string relativePath) where T : ScriptableObject
        {
            string path = $"{Root}/{relativePath}";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void CreateFolder(string name)
        {
            if (!AssetDatabase.IsValidFolder($"{Root}/{name}")) AssetDatabase.CreateFolder(Root, name);
        }
    }
}
