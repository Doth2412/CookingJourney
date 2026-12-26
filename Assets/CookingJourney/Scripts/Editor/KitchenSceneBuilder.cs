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
    /// Builds the whole restaurant from the models in ArtSource and invisible colliders. Running it again replaces the scene,
    /// so change this file or <see cref="ExpansionBuilder"/> instead of moving things by hand.
    /// </summary>
    public sealed class KitchenSceneBuilder
    {
        private const string ScenePath = KitchenAssets.Root + "/Scenes/Kitchen.unity";
        private const float CounterHeight = 1f;
        private const float CounterZ = 0.9f;

        private readonly SceneKit kit = new SceneKit();
        private readonly ExpansionBuilder expansion;

        private KitchenSceneBuilder() => expansion = new ExpansionBuilder(kit);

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
            BuildRoom();
            kit.Griddle("Griddle", new Vector3(-0.4f, SceneKit.BenchHeight, SceneKit.BackZ), 3);
            kit.Show(kit.Fryer(new Vector3(0.95f, SceneKit.BenchHeight, SceneKit.BackZ)), recipe: "fries");
            BuildDrinkMachine();
            BuildCrates();
            foreach (float x in new[] { -1.2f, 0f }) SceneKit.Board(new Vector3(x, CounterHeight + 0.015f, CounterZ - 0.08f));
            ManagementComputer computer = BuildSmallStations();
            BuildFirstShopProps();
            expansion.Build();

            KitchenAudio sounds = BuildAudio();
            Juice juice = null;
            (PlayerController player, PlayerInteractor interactor, PlayerHand hand, Camera camera) = BuildPlayer(ref juice);
            player.gameObject.AddComponent<Footsteps>().Set("kitchenAudio", sounds);
            CustomerLine customers = BuildCustomers();
            BuildMurmur(customers);
            BuildRoot(computer, sounds, juice, player, interactor, hand, BuildLighting(sun, camera), camera, customers);
        }

        private void BuildRoot(ManagementComputer computer, KitchenAudio sounds, Juice juice, PlayerController player,
            PlayerInteractor interactor, PlayerHand hand, StageLighting lighting, Camera camera, CustomerLine customers)
        {
            var root = new GameObject("Game");
            var document = root.AddComponent<UIDocument>();
            document.panelSettings = kit.Assets.PanelSettings;
            document.visualTreeAsset = kit.Assets.GameUi;
            var layout = root.AddComponent<RestaurantLayout>()
                .SetArray("griddles", kit.Griddles)
                .Set("player", player)
                .Set("customers", customers)
                .Set("lighting", lighting)
                .SetArray("objects", kit.StageObjects, (element, item) =>
                {
                    element.FindPropertyRelative("target").objectReferenceValue = item.target;
                    element.FindPropertyRelative("firstStage").intValue = item.firstStage;
                    element.FindPropertyRelative("lastStage").intValue = item.lastStage;
                    element.FindPropertyRelative("recipeId").stringValue = item.recipeId;
                    element.FindPropertyRelative("upgradeId").stringValue = item.upgradeId;
                    element.FindPropertyRelative("minSpots").intValue = item.minSpots;
                });
            var deliveries = root.AddComponent<DeliveryService>()
                .SetArray("stations", kit.Machines)
                .Set("customers", customers)
                .Set("droneModel", KitchenAssets.Model("drone"));
            root.AddComponent<GameRoot>()
                .Set("foodLook", kit.Assets.FoodLook)
                .Set("icons", kit.Assets.Icons)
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
                .Set("codeBoard", expansion.CodeBoard)
                .Set("titleView", BuildTitleView(camera))
                .Set("computer", computer)
                .Set("document", document);
        }

        /// <summary>The restaurant is seen from the customers' side. It stays right of the title, so each shot looks past its middle.</summary>
        private static TitleView BuildTitleView(Camera playerCamera)
        {
            var root = new GameObject("Title view");
            Camera camera = AddCamera(root);
            camera.fieldOfView = 55;
            camera.enabled = false;
            var shots = new (Vector3 from, Vector3 lookAt)[]
            {
                (new Vector3(-0.6f, 1.75f, 5.2f), new Vector3(1.1f, 1.25f, 0)),
                (new Vector3(-1.5f, 2.6f, 10.5f), new Vector3(2.4f, 1.3f, 1)),
                (new Vector3(-3, 4.8f, 17), new Vector3(4, 1.6f, 1)),
                (new Vector3(-3.5f, 5.5f, 20), new Vector3(5, 2.6f, 1))
            };
            return root.AddComponent<TitleView>()
                .Set("titleCamera", camera)
                .Set("playerCamera", playerCamera)
                .Set("heldThings", playerCamera.transform.Find("Held things").gameObject)
                .SetArray("shots", shots, (element, shot) =>
                {
                    element.FindPropertyRelative("from").vector3Value = shot.from;
                    element.FindPropertyRelative("lookAt").vector3Value = shot.lookAt;
                });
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
            volume.sharedProfile = kit.Assets.PostProcessing;
        }

        private static StageLighting BuildLighting(Light sun, Camera camera)
        {
            // Sky, sun, sun strength, then the light from above, around and below.
            var moods = new (string sky, string sun, float strength, string above, string around, string below)[]
            {
                ("#8ED1F0", "#FFF0D6", 0.95f, "#C4C8D2", "#C2B6AC", "#A89286"),
                ("#A9DDF2", "#FFE9C8", 0.95f, "#C8C4C6", "#C2B4A8", "#A88C80"),
                ("#9DB8EA", "#F6F4FF", 0.62f, "#A4A9BC", "#A2A6B8", "#8A8AA0"),
                ("#0D0B24", "#EAE4FF", 0.9f, "#B4ACDA", "#A9A2CC", "#8078B0")
            };
            return new GameObject("Lighting").AddComponent<StageLighting>()
                .Set("sun", sun)
                .Set("playerCamera", camera)
                .SetArray("moods", moods, (element, mood) =>
                {
                    element.FindPropertyRelative("sky").colorValue = KitchenAssets.ParseColor(mood.sky);
                    element.FindPropertyRelative("sun").colorValue = KitchenAssets.ParseColor(mood.sun);
                    element.FindPropertyRelative("sunIntensity").floatValue = mood.strength;
                    element.FindPropertyRelative("above").colorValue = KitchenAssets.ParseColor(mood.above);
                    element.FindPropertyRelative("around").colorValue = KitchenAssets.ParseColor(mood.around);
                    element.FindPropertyRelative("below").colorValue = KitchenAssets.ParseColor(mood.below);
                });
        }

        private void BuildRoom()
        {
            Transform kitchen = SceneKit.Model("first_kitchen", null, Vector3.zero).transform;
            kitchen.name = "First kitchen";
            SceneKit.Solid(kitchen, "Kitchen floor", new Vector3(0, -0.05f, -0.7f), new Vector3(6, 0.1f, 3.4f));
            SceneKit.Solid(kitchen, "Back wall", new Vector3(0, 1.5f, -2.44f), new Vector3(6, 3, 0.1f));
            SceneKit.Solid(kitchen, "Counter", new Vector3(0, CounterHeight / 2, CounterZ), new Vector3(6, CounterHeight, 0.6f));
            SceneKit.Solid(kitchen, "Back bench", new Vector3(0, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(5.9f, 0.88f, 0.9f));
            SceneKit.Solid(kitchen, "Side shelf", new Vector3(-2.65f, 0.4f, -0.4f), new Vector3(0.6f, 0.8f, 1.9f));

            Transform shop = kit.Show(SceneKit.Model("shop_1", null, Vector3.zero), to: 0).transform;
            shop.name = "First shop";
            SceneKit.Solid(shop, "Shop floor", new Vector3(0, -0.05f, 3.5f), new Vector3(6, 0.1f, 5f));
            SceneKit.Solid(shop, "Left wall", new Vector3(-3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f));
            SceneKit.Solid(shop, "Right wall", new Vector3(3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f));
            SceneKit.Solid(shop, "Front wall left", new Vector3(-1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f));
            SceneKit.Solid(shop, "Front wall right", new Vector3(1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f));
        }

        private void BuildDrinkMachine()
        {
            var position = new Vector3(2.1f, SceneKit.BenchHeight, SceneKit.BackZ);
            Transform machine = SceneKit.Point(null, "Drink machine", position);
            SceneKit.Model("drink_machine", machine, position);
            SceneKit.Solid(machine, "Body", position + new Vector3(0, 0.38f, -0.16f), new Vector3(0.62f, 0.76f, 0.32f));
            CookingSlot slot = kit.Slot(machine, "Tap", new Vector3(0, 0.045f, 0.13f), new Vector3(0.45f, 0.4f, 0.3f), "Pour", true, "soda");
            machine.gameObject.AddComponent<CookingStation>().SetArray("slots", new[] { slot });
            kit.Show(machine.gameObject, recipe: "soda");
        }

        private void BuildCrates()
        {
            const float towardsPlayer = 90;
            var shelf = new Vector3(-2.6f, 0.8f, 0);
            SceneKit.Crate("patty", new Vector3(-1.45f, SceneKit.BenchHeight, SceneKit.BackZ));
            SceneKit.Crate("bun", shelf + Vector3.forward * 0.3f, towardsPlayer);
            kit.Show(SceneKit.Crate("cheese", shelf + Vector3.back * 0.15f, towardsPlayer), recipe: "cheeseburger");
            kit.Show(SceneKit.Crate("lettuce", shelf + Vector3.back * 0.6f, towardsPlayer), recipe: "garden");
            kit.Show(SceneKit.Crate("tomato", shelf + Vector3.back * 1.05f, towardsPlayer), recipe: "garden");
            kit.Show(SceneKit.Crate("fries", new Vector3(1.6f, SceneKit.BenchHeight, SceneKit.BackZ)), recipe: "fries");
        }

        private static ManagementComputer BuildSmallStations()
        {
            SceneKit.Station("Trash bin", "trash_bin", new Vector3(2.7f, 0, -0.4f), Vector3.up * 0.35f, new Vector3(0.45f, 0.7f, 0.45f))
                .AddComponent<TrashBin>();
            SceneKit.Station("Service bell", "bell", new Vector3(1.1f, CounterHeight + 0.05f, CounterZ - 0.1f), Vector3.zero, new Vector3(0.2f, 0.14f, 0.2f))
                .AddComponent<ServiceBell>();

            GameObject sign = SceneKit.Station("Open sign", "open_sign", new Vector3(1.75f, CounterHeight + 0.2f, CounterZ - 0.1f),
                Vector3.zero, new Vector3(0.56f, 0.38f, 0.08f));
            sign.AddComponent<OpenSign>().Set("sign", sign.transform.GetChild(0).Find("Board"));

            return SceneKit.Station("Computer", "computer", new Vector3(2.6f, CounterHeight + 0.22f, CounterZ - 0.02f),
                Vector3.zero, new Vector3(0.52f, 0.44f, 0.42f)).AddComponent<ManagementComputer>();
        }

        /// <summary>Things that show the player what each shop upgrade bought.</summary>
        private void BuildFirstShopProps()
        {
            FirstProp("sign", "shop_sign", new Vector3(0, 2.72f, 5.93f));
            FirstProp("neon", "neon", new Vector3(0, 2.28f, 5.85f));
            FirstProp("flyers", "flyers", new Vector3(-2.97f, 1.75f, 2.35f));
            FirstProp("chairs", "chairs", new Vector3(2.65f, 0, 4));
        }

        private void FirstProp(string upgradeId, string model, Vector3 position) =>
            kit.Show(SceneKit.Model(model, null, position), to: 0, upgrade: upgradeId).name = $"Prop {upgradeId}";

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
            ParticleSystem crumbs = kit.Particles(parent);
            ParticleSystem.MainModule main = crumbs.main;
            main.gravityModifier = 0.8f;
            ParticleSystem.ShapeModule shape = crumbs.shape;
            shape.enabled = false;
            return crumbs;
        }

        private CustomerLine BuildCustomers()
        {
            var line = new GameObject("Customers");
            Transform[] doors = expansion.Doors.Select((position, act) => SceneKit.Point(line.transform, $"Door {act + 1}", position)).ToArray();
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
                .SetArray("doors", doors)
                .SetArray("spots", kit.Spots)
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
            return root.AddComponent<KitchenAudio>().Set("bank", kit.Assets.SoundBank).SetArray("voices", voices);
        }

        private MusicPlayer BuildMusic()
        {
            var root = new GameObject("Music");
            var music = root.AddComponent<MusicPlayer>().Set("bank", kit.Assets.SoundBank);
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
