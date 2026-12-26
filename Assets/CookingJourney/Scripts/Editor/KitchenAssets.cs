using System;
using System.Linq;
using CookingJourney.Game;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace CookingJourney.Editor
{
    /// <summary>Creates or updates the assets that the scene needs.</summary>
    public sealed class KitchenAssets
    {
        public const string Root = "Assets/CookingJourney";

        public FoodLook FoodLook { get; }
        public SoundBank SoundBank { get; }
        public IconSet Icons { get; }
        public RestaurantPlan Plan { get; }
        public PanelSettings PanelSettings { get; }
        public VisualTreeAsset GameUi { get; } = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{Root}/UI/Game.uxml");
        public Material Smoke { get; }

        public static Font BoldFont => AssetDatabase.LoadAssetAtPath<Font>($"{Root}/UI/Fonts/Roboto-Bold.ttf");

        /// <summary>The one material of every model. Its texture holds the colour table from ArtSource.</summary>
        public Material Palette { get; }
        public VolumeProfile PostProcessing { get; }

        public KitchenAssets()
        {
            CreateFolder("Materials");
            CreateFolder("Data");
            CreateFolder("Prefabs");
            CreateFolder("Scenes");
            Palette = CreatePalette();
            Smoke = LoadOrCreateMaterial("Smoke", "Universal Render Pipeline/Particles/Unlit", Color.white);
            FoodLook = CreateFoodLook();
            SoundBank = AudioAssets.FillBank(LoadOrCreate<SoundBank>("Data/SoundBank.asset"));
            Icons = LoadOrCreate<IconSet>("Data/Icons.asset").SetArray("icons", AssetDatabase.FindAssets("t:Texture2D", new[] { $"{Root}/UI/Icons" })
                .Select(id => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(id))).ToArray());
            Plan = LoadOrCreate<RestaurantPlan>("Data/RestaurantPlan.asset");
            PanelSettings = CreatePanelSettings();
            PostProcessing = CreatePostProcessing();
        }

        /// <summary>Finds a model by its name in ArtSource, whatever folder it is in.</summary>
        public static GameObject Model(string name)
        {
            foreach (string folder in new[] { "Food", "Kitchen", "Machines", "People", "Props", "Rooms", "Tools" })
            {
                var model = AssetDatabase.LoadAssetAtPath<GameObject>($"{ModelImportRules.Folder}{folder}/{name}.fbx");
                if (model != null) return model;
            }
            throw new ArgumentException($"There is no model named '{name}'. Export it from ArtSource first.");
        }

        public static Color ParseColor(string hexColor)
        {
            ColorUtility.TryParseHtmlString(hexColor, out Color color);
            return color;
        }

        private FoodLook CreateFoodLook()
        {
            var entries = new (string id, float height, string color)[]
            {
                ("bun", 0.045f, "#E9A145"),
                ("patty", 0.046f, "#D2423C"),
                ("cheese", 0.013f, "#FFC72C"),
                ("lettuce", 0.016f, "#6CC23C"),
                ("tomato", 0.02f, "#EE4B33"),
                ("fries", 0.16f, "#F6E3A0"),
                ("soda", 0.16f, "#EE4B33"),
                ("bacon", 0.018f, "#C2402F"),
                ("sausage", 0.054f, "#D8705A"),
                ("shake", 0.22f, "#FF9BB0"),
                ("glow", 0.015f, "#7CFF3A"),
                ("long-fries", 0.6f, "#FFE27A"),
                ("mystery", 0.066f, "#8A4FD0"),
                ("antigrav", 0.02f, "#6FE8FF"),
                ("cosmic-fries", 0.17f, "#B58CFF"),
                ("black-hole", 0.065f, "#2A2140")
            };
            return LoadOrCreate<FoodLook>("Data/FoodLook.asset").SetArray("entries", entries, (element, entry) =>
            {
                element.FindPropertyRelative("ingredientId").stringValue = entry.id;
                element.FindPropertyRelative("model").objectReferenceValue = Model(entry.id.Replace('-', '_'));
                element.FindPropertyRelative("height").floatValue = entry.height;
                element.FindPropertyRelative("color").colorValue = ParseColor(entry.color);
            });
        }

        private static Material CreatePalette()
        {
            bool isFirstTime = AssetDatabase.LoadAssetAtPath<Material>(ModelImportRules.PalettePath) == null;
            Material palette = LoadOrCreateMaterial("Palette", "Universal Render Pipeline/Lit", Color.white);
            palette.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{ModelImportRules.Folder}Palette.png"));
            palette.SetTexture("_EmissionMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{ModelImportRules.Folder}PaletteGlow.png"));
            palette.SetColor("_EmissionColor", Color.white * 1.8f);
            palette.EnableKeyword("_EMISSION");
            palette.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
            palette.SetFloat("_Smoothness", 0.9f);
            palette.SetFloat("_SmoothnessTextureChannel", 1);
            palette.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
            palette.SetFloat("_EnvironmentReflections", 0);
            palette.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
            EditorUtility.SetDirty(palette);
            // Models that were imported before their material existed do not point to it yet.
            if (isFirstTime) AssetDatabase.ImportAsset($"{Root}/Models", ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
            return palette;
        }

        /// <summary>A soft glow and a hint of darker corners.</summary>
        private static VolumeProfile CreatePostProcessing()
        {
            var profile = LoadOrCreate<VolumeProfile>("Data/PostProcessing.asset");
            var bloom = Effect<Bloom>(profile);
            bloom.threshold.Override(1.05f);
            bloom.intensity.Override(0.55f);
            bloom.scatter.Override(0.6f);
            bloom.maxIterations.Override(4);
            // The colour table is already what should reach the screen, so nothing may bend it.
            Effect<Tonemapping>(profile).mode.Override(TonemappingMode.None);
            var vignette = Effect<Vignette>(profile);
            vignette.intensity.Override(0.2f);
            vignette.smoothness.Override(0.5f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static T Effect<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T effect)) return effect;
            effect = profile.Add<T>();
            AssetDatabase.AddObjectToAsset(effect, profile);
            return effect;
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

        public static void CreateFolder(string name)
        {
            string path = $"{Root}/{name}";
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(path), System.IO.Path.GetFileName(path));
        }
    }
}
