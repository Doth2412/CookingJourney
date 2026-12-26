using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace CookingJourney.Editor
{
    /// <summary>
    /// Builds the scene around the restaurant: player, customers, light, sound and UI. The restaurant itself is not in the scene.
    /// <see cref="RestaurantLayout"/> puts it together from the prefabs that <see cref="ActPrefabs"/> wrote.
    /// </summary>
    public sealed class KitchenSceneBuilder
    {
        private const string ScenePath = KitchenAssets.Root + "/Scenes/Kitchen.unity";
        private readonly KitchenAssets assets = new KitchenAssets();

        [MenuItem("Cooking Journey/Rebuild Kitchen Scene")]
        public static void Rebuild()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
        }

        public static void Build()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new KitchenSceneBuilder().BuildAll();
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private void BuildAll()
        {
            Light sun = BuildSun();
            BuildPostProcessing();
            KitchenAudio sounds = BuildAudio();
            Juice juice = null;
            (PlayerController player, PlayerInteractor interactor, PlayerHand hand, Camera camera) = BuildPlayer(ref juice);
            player.gameObject.AddComponent<Footsteps>().Set("kitchenAudio", sounds);
            CustomerLine customers = BuildCustomers();
            BuildMurmur(customers);
            RestaurantLayout layout = BuildRestaurant(player, BuildLighting(sun, camera));
            BuildRoot(layout, sounds, juice, player, interactor, hand, camera, customers);
        }

        private RestaurantLayout BuildRestaurant(PlayerController player, StageLighting lighting) =>
            new GameObject("Restaurant").AddComponent<RestaurantLayout>()
                .Set("plan", assets.Plan)
                .Set("player", player)
                .Set("lighting", lighting);

        private void BuildRoot(RestaurantLayout layout, KitchenAudio sounds, Juice juice, PlayerController player,
            PlayerInteractor interactor, PlayerHand hand, Camera camera, CustomerLine customers)
        {
            var root = new GameObject("Game");
            var document = root.AddComponent<UIDocument>();
            document.panelSettings = assets.PanelSettings;
            document.visualTreeAsset = assets.GameUi;
            var deliveries = root.AddComponent<DeliveryService>()
                .Set("restaurant", layout)
                .Set("customers", customers)
                .Set("droneModel", KitchenAssets.Model("drone"));
            root.AddComponent<GameRoot>()
                .Set("foodLook", assets.FoodLook)
                .Set("icons", assets.Icons)
                .Set("kitchenAudio", sounds)
                .Set("music", BuildMusic())
                .Set("juice", juice)
                .Set("player", player)
                .Set("interactor", interactor)
                .Set("hand", hand)
                .Set("playerCamera", camera)
                .Set("customers", customers)
                .Set("deliveries", deliveries)
                .Set("layout", layout)
                .Set("titleView", BuildTitleView(camera))
                .Set("document", document);
        }

        private static TitleView BuildTitleView(Camera playerCamera)
        {
            var root = new GameObject("Title view");
            Camera camera = AddCamera(root);
            camera.fieldOfView = 55;
            camera.enabled = false;
            return root.AddComponent<TitleView>()
                .Set("titleCamera", camera)
                .Set("playerCamera", playerCamera)
                .Set("heldThings", playerCamera.transform.Find("Held things").gameObject);
        }

        private static Camera AddCamera(GameObject owner)
        {
            var camera = owner.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 450;
            camera.clearFlags = CameraClearFlags.SolidColor;
            UniversalAdditionalCameraData rendering = camera.GetUniversalAdditionalCameraData();
            rendering.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            rendering.renderPostProcessing = true;
            return camera;
        }

        private static Light BuildSun()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sun.transform.rotation = Quaternion.Euler(55, -30, 0);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            BuildFill();
            return sun;
        }

        /// <summary>A weak light from the restaurant, so that what the cook faces at the back is not flat.</summary>
        private static void BuildFill()
        {
            var fill = new GameObject("Fill light").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.shadows = LightShadows.None;
            fill.intensity = 0.4f;
            fill.color = new Color(1, 0.97f, 0.92f);
            fill.transform.rotation = Quaternion.Euler(28, 155, 0);
        }

        private void BuildPostProcessing()
        {
            var volume = new GameObject("Post processing").AddComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = assets.PostProcessing;
        }

        private static StageLighting BuildLighting(Light sun, Camera camera)
        {
            return new GameObject("Lighting").AddComponent<StageLighting>()
                .Set("sun", sun)
                .Set("playerCamera", camera);
        }

        private (PlayerController, PlayerInteractor, PlayerHand, Camera) BuildPlayer(ref Juice juice)
        {
            var body = new GameObject("Player") { tag = "Player" };
            body.transform.position = new Vector3(0, 0.05f, -0.5f);
            var controller = body.AddComponent<CharacterController>();
            controller.height = 1.75f;
            controller.radius = 0.25f;
            controller.center = Vector3.up * 0.9f;

            // The pivot shakes, the head turns, and neither disturbs the other.
            Transform head = SceneKit.Point(body.transform, "Head", body.transform.position + Vector3.up * 1.62f);
            var eye = new GameObject("Eye") { tag = "MainCamera" };
            eye.transform.SetParent(head, false);
            Camera camera = AddCamera(eye);
            eye.AddComponent<AudioListener>();

            Transform holder = SceneKit.Point(eye.transform, "Held things", eye.transform.position + new Vector3(0.28f, -0.27f, 0.55f));
            holder.gameObject.AddComponent<HandView>().Set("eye", head);
            GameObject bareHand = SceneKit.Point(holder, "Bare hand", holder.position).gameObject;
            GameObject palm = SceneKit.Model("hand", bareHand.transform, holder.position);
            GameObject tray = SceneKit.Model("tray", bareHand.transform, holder.position + new Vector3(0.02f, -0.12f, 0.12f));
            tray.SetActive(false);

            var player = body.AddComponent<PlayerController>().Set("head", head);
            var hand = body.AddComponent<PlayerHand>()
                .Set("anchor", SceneKit.Point(holder, "Anchor", holder.position)).Set("palm", palm).Set("tray", tray);
            var tools = new (ToolKind kind, GameObject model)[]
            {
                (ToolKind.Hand, bareHand),
                (ToolKind.PattyGun, ToolModel(holder, "patty_gun")),
                (ToolKind.SauceHose, ToolModel(holder, "sauce_hose")),
                (ToolKind.GravityGlove, ToolModel(holder, "gravity_glove"))
            };
            foreach (Renderer part in holder.GetComponentsInChildren<Renderer>(true)) part.shadowCastingMode = ShadowCastingMode.Off;
            var interactor = body.AddComponent<PlayerInteractor>()
                .Set("eye", head).Set("hand", hand).Set("controller", player)
                .SetArray("toolModels", tools, (element, tool) =>
                {
                    element.FindPropertyRelative("kind").intValue = (int)tool.kind;
                    element.FindPropertyRelative("model").objectReferenceValue = tool.model;
                });
            var effects = new GameObject("Juice");
            juice = effects.AddComponent<Juice>().Set("crumbs", BuildCrumbs(effects)).Set("cameraPivot", eye.transform);
            return (player, interactor, hand, camera);
        }

        /// <summary>Tools sit a little below the food they share the hand with.</summary>
        private static GameObject ToolModel(Transform holder, string name)
        {
            GameObject model = SceneKit.Model(name, holder, holder.position + new Vector3(0.03f, -0.05f, 0));
            model.SetActive(false);
            return model;
        }

        private ParticleSystem BuildCrumbs(GameObject parent)
        {
            ParticleSystem crumbs = SceneKit.Particles(parent, assets.Smoke);
            ParticleSystem.MainModule main = crumbs.main;
            main.gravityModifier = 0.8f;
            ParticleSystem.ShapeModule shape = crumbs.shape;
            shape.enabled = false;
            return crumbs;
        }

        private CustomerLine BuildCustomers()
        {
            var line = new GameObject("Customers");
            CustomerLook[] looks =
            {
                Look("neighbour", "neighbour", 1.95f),
                Look("hurried", "hurried", 2f),
                Look("mr-bay", "mr_bay", 1.75f),
                Look("tourists", "tourists", 1.85f),
                Look("reviewer", "reviewer", 1.98f),
                Look("celebrity", "celebrity", 2.2f),
                Look("robot", "robot_guest", 2.1f),
                Look("alien", "alien", 2.15f),
                Look("future-self", "future_self", 2.2f)
            };
            return line.AddComponent<CustomerLine>()
                .Set("avatarPrefab", BuildCustomerPrefab())
                .SetArray("looks", looks, (element, look) =>
                {
                    element.FindPropertyRelative("customerId").stringValue = look.customerId;
                    element.FindPropertyRelative("model").objectReferenceValue = look.model;
                    element.FindPropertyRelative("bubbleHeight").floatValue = look.bubbleHeight;
                });
        }

        private static CustomerLook Look(string id, string model, float bubbleHeight) => new CustomerLook
        {
            customerId = id, model = KitchenAssets.Model(model), bubbleHeight = bubbleHeight
        };

        /// <summary>Only what all customers share. The model comes from their look.</summary>
        private static CustomerAvatar BuildCustomerPrefab()
        {
            var root = new GameObject("Customer");
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = Vector3.up * 0.85f;
            collider.height = 1.7f;
            collider.radius = 0.4f;
            root.AddComponent<CustomerAvatar>()
                .Set("bubbleAnchor", SceneKit.Point(root.transform, "Bubble", new Vector3(0, 1.95f, 0)))
                .Set("fanModel", KitchenAssets.Model("fan"));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{KitchenAssets.Root}/Prefabs/Customer.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<CustomerAvatar>();
        }

        private KitchenAudio BuildAudio()
        {
            var root = new GameObject("Audio");
            AudioSource[] voices = Enumerable.Range(0, 20).Select(i =>
            {
                var voice = SceneKit.Point(root.transform, $"Voice {i + 1}", Vector3.zero).gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0.6f;
                voice.minDistance = 2;
                return voice;
            }).ToArray();
            return root.AddComponent<KitchenAudio>().Set("bank", assets.SoundBank).SetArray("voices", voices);
        }

        private MusicPlayer BuildMusic()
        {
            var root = new GameObject("Music");
            var music = root.AddComponent<MusicPlayer>().Set("bank", assets.SoundBank);
            foreach (string layer in new[] { "bed", "drums", "melody", "sparkle" }) music.Set(layer, Loop(root, null));
            return music;
        }

        private static void BuildMurmur(CustomerLine customers)
        {
            var root = new GameObject("Crowd murmur");
            AudioSource source = Loop(root, AudioAssets.Effect("Crowd"));
            source.playOnAwake = true;
            root.AddComponent<CrowdMurmur>().Set("source", source).Set("customers", customers);
        }

        /// <summary>A silent loop that is heard from everywhere, and never dropped in favour of a short sound.</summary>
        private static AudioSource Loop(GameObject owner, AudioClip clip)
        {
            var source = owner.AddComponent<AudioSource>();
            source.clip = clip;
            source.loop = true;
            source.playOnAwake = false;
            source.volume = 0;
            source.priority = 0;
            return source;
        }
    }
}
