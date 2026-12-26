using System.Collections.Generic;
using System.Linq;
using CookingJourney.Core;
using CookingJourney.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace CookingJourney.Editor
{
    /// <summary>
    /// Builds the whole restaurant from boxes. Running it again replaces the scene,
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
            BuildLight();
            BuildRoom();
            kit.Griddle("Griddle", new Vector3(-0.4f, SceneKit.BenchHeight, SceneKit.BackZ), 3);
            kit.Show(kit.Fryer(new Vector3(0.95f, SceneKit.BenchHeight, SceneKit.BackZ)), recipe: "fries");
            BuildDrinkMachine();
            BuildCrates();
            foreach (float x in new[] { -1.2f, 0f }) kit.Board(new Vector3(x, CounterHeight + 0.015f, CounterZ - 0.08f));
            ManagementComputer computer = BuildSmallStations();
            BuildFirstShopProps();
            expansion.Build();

            Juice juice = null;
            (PlayerController player, PlayerInteractor interactor, PlayerHand hand, Camera camera) = BuildPlayer(ref juice);
            CustomerLine customers = BuildCustomers();
            BuildRoot(computer, juice, player, interactor, hand, camera, customers);
        }

        private void BuildRoot(ManagementComputer computer, Juice juice, PlayerController player, PlayerInteractor interactor,
            PlayerHand hand, Camera camera, CustomerLine customers)
        {
            var root = new GameObject("Game");
            var document = root.AddComponent<UIDocument>();
            document.panelSettings = kit.Assets.PanelSettings;
            document.visualTreeAsset = kit.Assets.GameUi;
            var layout = root.AddComponent<RestaurantLayout>()
                .SetArray("griddles", kit.Griddles)
                .Set("player", player)
                .Set("customers", customers)
                .Set("playerCamera", camera)
                .SetArray("skyColors", new[] { "#8CCBF2", "#F7C08A", "#8FA3C9", "#0B0A1E" },
                    (element, color) => element.colorValue = KitchenAssets.ParseColor(color))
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
                .Set("material", kit.Assets.FoodLook.Material);
            root.AddComponent<GameRoot>()
                .Set("foodLook", kit.Assets.FoodLook)
                .Set("kitchenAudio", BuildAudio())
                .Set("music", new GameObject("Music").AddComponent<MusicPlayer>())
                .Set("juice", juice)
                .Set("player", player)
                .Set("interactor", interactor)
                .Set("hand", hand)
                .Set("playerCamera", camera)
                .Set("customers", customers)
                .Set("deliveries", deliveries)
                .Set("layout", layout)
                .Set("codeBoard", expansion.CodeBoard)
                .Set("computer", computer)
                .Set("document", document);
        }

        private static void BuildLight()
        {
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.intensity = 1.3f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(55, -30, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.58f, 0.55f);
        }

        private void BuildRoom()
        {
            Transform kitchen = new GameObject("First kitchen").transform;
            kit.Box(kitchen, "Kitchen floor", new Vector3(0, -0.05f, -0.7f), new Vector3(6, 0.1f, 3.4f), "FloorTile", "#C9BBA8");
            kit.Box(kitchen, "Back wall", new Vector3(0, 1.5f, -2.44f), new Vector3(6, 3, 0.1f), "Wall", "#F1DEC0");
            kit.Box(kitchen, "Counter", new Vector3(0, CounterHeight / 2, CounterZ), new Vector3(6, CounterHeight, 0.6f), "Counter", "#B5523B");
            kit.Box(kitchen, "Back bench", new Vector3(0, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(5.9f, 0.88f, 0.9f), "Metal", "#A8B0B5");
            kit.Box(kitchen, "Side shelf", new Vector3(-2.65f, 0.4f, -0.4f), new Vector3(0.6f, 0.8f, 1.9f), "Shelf", "#8A5F41");

            Transform shop = kit.Show(new GameObject("First shop"), to: 0).transform;
            kit.Box(shop, "Shop floor", new Vector3(0, -0.05f, 3.5f), new Vector3(6, 0.1f, 5f), "FloorWood", "#A9744F");
            kit.Box(shop, "Left wall", new Vector3(-3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f), "Wall", "#F1DEC0");
            kit.Box(shop, "Right wall", new Vector3(3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f), "Wall", "#F1DEC0");
            kit.Box(shop, "Front wall left", new Vector3(-1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f), "WallFront", "#D9785A");
            kit.Box(shop, "Front wall right", new Vector3(1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f), "WallFront", "#D9785A");
            kit.Box(shop, "Street", new Vector3(0, -0.08f, 9), new Vector3(20, 0.1f, 6), "Street", "#77777D");
        }

        private void BuildDrinkMachine()
        {
            Transform machine = SceneKit.Point(null, "Drink machine", new Vector3(2.1f, SceneKit.BenchHeight, SceneKit.BackZ));
            kit.Box(machine, "Body", new Vector3(0, 0.35f, -0.15f), new Vector3(0.6f, 0.7f, 0.3f), "Drink", "#3C7FC0");
            CookingSlot slot = kit.Slot(machine, "Tap", new Vector3(0, 0.01f, 0.15f), new Vector3(0.45f, 0.4f, 0.3f), true, "soda");
            machine.gameObject.AddComponent<CookingStation>().SetArray("slots", new[] { slot });
            kit.Show(machine.gameObject, recipe: "soda");
        }

        private void BuildCrates()
        {
            var shelf = new Vector3(-2.6f, 0.8f, 0);
            kit.Crate("patty", new Vector3(-1.45f, SceneKit.BenchHeight, SceneKit.BackZ), "#D2423C");
            kit.Crate("bun", shelf + Vector3.forward * 0.3f, "#E0A050");
            kit.Show(kit.Crate("cheese", shelf + Vector3.back * 0.15f, "#FFC928"), recipe: "cheeseburger");
            kit.Show(kit.Crate("lettuce", shelf + Vector3.back * 0.6f, "#6CBF3C"), recipe: "garden");
            kit.Show(kit.Crate("tomato", shelf + Vector3.back * 1.05f, "#F0503C"), recipe: "garden");
            kit.Show(kit.Crate("fries", new Vector3(1.6f, SceneKit.BenchHeight, SceneKit.BackZ), "#F6E3A0"), recipe: "fries");
        }

        private ManagementComputer BuildSmallStations()
        {
            kit.Box(null, "Trash bin", new Vector3(2.7f, 0.35f, -0.4f), new Vector3(0.45f, 0.7f, 0.45f), "Trash", "#4F6B57").AddComponent<TrashBin>();
            kit.Box(null, "Service bell", new Vector3(1.1f, CounterHeight + 0.05f, CounterZ - 0.1f), new Vector3(0.16f, 0.1f, 0.16f), "Gold", "#F2C230").AddComponent<ServiceBell>();

            GameObject sign = kit.Box(null, "Open sign", new Vector3(1.75f, CounterHeight + 0.2f, CounterZ - 0.1f), new Vector3(0.5f, 0.35f, 0.05f), "Sign", "#D93636");
            sign.AddComponent<OpenSign>().Set("sign", sign.GetComponent<Renderer>());

            GameObject desk = kit.Box(null, "Computer", new Vector3(2.6f, CounterHeight + 0.22f, CounterZ - 0.05f), new Vector3(0.5f, 0.42f, 0.35f), "Computer", "#D8D2C0");
            GameObject screen = kit.Box(null, "Screen", new Vector3(2.6f, CounterHeight + 0.24f, CounterZ - 0.23f), new Vector3(0.4f, 0.3f, 0.02f), "Screen", "#4FD08A");
            screen.transform.SetParent(desk.transform, true);
            return desk.AddComponent<ManagementComputer>();
        }

        /// <summary>Things that show the player what each shop upgrade bought.</summary>
        private void BuildFirstShopProps()
        {
            FirstProp("sign", new Vector3(0, 2.6f, 5.95f), new Vector3(2.6f, 0.6f, 0.08f), "SignBoard", "#F2C230");
            FirstProp("neon", new Vector3(0, 2.15f, 5.9f), new Vector3(2.2f, 0.12f, 0.08f), "Neon", "#FF4FA3");
            FirstProp("flyers", new Vector3(-2.97f, 1.6f, 3f), new Vector3(0.03f, 0.9f, 1.4f), "Flyer", "#7AD0E8");
            FirstProp("chairs", new Vector3(2.6f, 0.25f, 4f), new Vector3(0.5f, 0.5f, 2.2f), "Bench", "#5A8FBF");
        }

        private void FirstProp(string upgradeId, Vector3 position, Vector3 size, string material, string color) =>
            kit.Show(kit.Box(null, $"Prop {upgradeId}", position, size, material, color), to: 0, upgrade: upgradeId);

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
            var camera = eye.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 400;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            eye.AddComponent<AudioListener>();
            Transform handAnchor = SceneKit.Point(eye.transform, "Hand", eye.transform.position + new Vector3(0.28f, -0.27f, 0.55f));

            var player = body.AddComponent<PlayerController>().Set("head", head);
            var hand = body.AddComponent<PlayerHand>().Set("anchor", handAnchor);
            var tools = new (ToolKind kind, GameObject model)[]
            {
                (ToolKind.PattyGun, ToolModel(eye.transform, "Patty gun", new Vector3(0.12f, 0.12f, 0.6f), "#C0392B")),
                (ToolKind.SauceHose, ToolModel(eye.transform, "Sauce hose", new Vector3(0.09f, 0.09f, 0.7f), "#E67E22")),
                (ToolKind.GravityGlove, ToolModel(eye.transform, "Gravity glove", new Vector3(0.16f, 0.16f, 0.22f), "#8E5CFF"))
            };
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

        private GameObject ToolModel(Transform eye, string name, Vector3 size, string color)
        {
            GameObject model = kit.Shape(PrimitiveType.Cube, eye, name, new Vector3(0.24f, -0.24f, 0.5f), size, name, color);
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
                Look("neighbour", "#6FA8DC"),
                Look("hurried", "#F0A040", new Vector3(0.85f, 1.05f, 0.85f)),
                Look("mr-bay", "#B8A8D8", new Vector3(0.95f, 0.88f, 0.95f), "#5B4636", PrimitiveType.Cylinder, new Vector3(0.5f, 0.06f, 0.5f)),
                Look("tourists", "#7CC27C", Vector3.one * 0.9f, "#FFFFFF", PrimitiveType.Cylinder, new Vector3(0.35f, 0.08f, 0.35f)),
                Look("reviewer", "#40405A", Vector3.one, "#F2C230", PrimitiveType.Cube, new Vector3(0.3f, 0.12f, 0.3f)),
                Look("celebrity", "#FF6FB5", new Vector3(0.95f, 1.12f, 0.95f), "#FFE680", PrimitiveType.Sphere, Vector3.one * 0.35f),
                Look("robot", "#AEB6BF", new Vector3(1.05f, 1, 1.05f), "#E74C3C", PrimitiveType.Cylinder, new Vector3(0.05f, 0.18f, 0.05f)),
                Look("alien", "#7BEA6B", new Vector3(0.85f, 1.05f, 0.85f), "#B6FF9E", PrimitiveType.Sphere, new Vector3(0.12f, 0.35f, 0.12f)),
                Look("future-self", "#F2F2F2", Vector3.one, "#36C5F0", PrimitiveType.Cube, new Vector3(0.4f, 0.1f, 0.4f))
            };
            return line.AddComponent<CustomerLine>()
                .Set("avatarPrefab", BuildCustomerPrefab())
                .SetArray("doors", doors)
                .SetArray("spots", kit.Spots)
                .SetArray("looks", looks, (element, look) =>
                {
                    element.FindPropertyRelative("customerId").stringValue = look.customerId;
                    element.FindPropertyRelative("color").colorValue = look.color;
                    element.FindPropertyRelative("scale").vector3Value = look.scale;
                    element.FindPropertyRelative("hatColor").colorValue = look.hatColor;
                    element.FindPropertyRelative("hatShape").intValue = (int)look.hatShape;
                    element.FindPropertyRelative("hatSize").vector3Value = look.hatSize;
                });
        }

        private static CustomerLook Look(string id, string color, Vector3? scale = null, string hatColor = "#FFFFFF",
            PrimitiveType hat = PrimitiveType.Cube, Vector3 hatSize = default) => new CustomerLook
        {
            customerId = id, color = KitchenAssets.ParseColor(color), scale = scale ?? Vector3.one,
            hatColor = KitchenAssets.ParseColor(hatColor), hatShape = hat, hatSize = hatSize
        };

        /// <summary>A bean with eyes and loose hands. It faces its own forward direction.</summary>
        private CustomerAvatar BuildCustomerPrefab()
        {
            var root = new GameObject("Customer");
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = Vector3.up * 0.85f;
            collider.height = 1.7f;
            collider.radius = 0.4f;

            Transform body = SceneKit.Point(root.transform, "Body", Vector3.zero);
            GameObject bean = kit.Shape(PrimitiveType.Capsule, body, "Bean", new Vector3(0, 0.85f, 0), new Vector3(0.7f, 0.85f, 0.6f), "Customer", "#FFFFFF");
            foreach (float side in new[] { -1f, 1f })
            {
                kit.Shape(PrimitiveType.Sphere, body, "Eye", new Vector3(side * 0.12f, 1.3f, 0.25f), Vector3.one * 0.14f, "EyeWhite", "#FFFFFF");
                kit.Shape(PrimitiveType.Sphere, body, "Pupil", new Vector3(side * 0.12f, 1.3f, 0.31f), Vector3.one * 0.06f, "EyeBlack", "#1A1A1A");
                kit.Shape(PrimitiveType.Sphere, body, "Hand", new Vector3(side * 0.45f, 0.8f, 0.12f), Vector3.one * 0.17f, "HandSkin", "#F2D0B0");
            }

            Transform bubble = SceneKit.Point(root.transform, "Bubble", new Vector3(0, 1.95f, 0));
            root.AddComponent<CustomerAvatar>()
                .Set("body", body).Set("skin", bean.GetComponent<Renderer>()).Set("bubbleAnchor", bubble);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{KitchenAssets.Root}/Prefabs/Customer.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<CustomerAvatar>();
        }

        private KitchenAudio BuildAudio()
        {
            var root = new GameObject("Audio");
            AudioSource[] voices = Enumerable.Range(0, 12).Select(i =>
            {
                var voice = SceneKit.Point(root.transform, $"Voice {i + 1}", Vector3.zero).gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0.6f;
                return voice;
            }).ToArray();
            return root.AddComponent<KitchenAudio>().SetArray("voices", voices).SetArray("sizzles", kit.Sizzles);
        }
    }
}
