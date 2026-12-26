using System.Collections.Generic;
using System.Linq;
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
    /// Builds the act one kitchen from boxes. Running it again replaces the scene,
    /// so change this file instead of moving things by hand.
    /// </summary>
    public sealed class KitchenSceneBuilder
    {
        private const string ScenePath = KitchenAssets.Root + "/Scenes/Kitchen.unity";
        private const float CounterHeight = 1f;
        private const float CounterZ = 0.9f;
        private const float BackZ = -1.75f;

        private readonly KitchenAssets assets = new KitchenAssets();
        private readonly List<(string recipeId, GameObject target)> unlockables = new List<(string, GameObject)>();
        private readonly List<(string upgradeId, GameObject target)> props = new List<(string, GameObject)>();
        private readonly List<AudioSource> sizzles = new List<AudioSource>();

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
            AddToBuildSettings();
        }

        private void BuildAll()
        {
            BuildLight();
            BuildRoom();
            CookingStation griddle = BuildGriddle();
            BuildFryer();
            BuildDrinkMachine();
            BuildCrates();
            BuildBoards();
            ManagementComputer computer = BuildSmallStations();
            BuildShopProps();
            (PlayerController player, PlayerInteractor interactor, PlayerHand hand, Camera camera) = BuildPlayer();
            CustomerLine customers = BuildCustomers();
            KitchenAudio audio = BuildAudio();

            var root = new GameObject("Game");
            var document = root.AddComponent<UIDocument>();
            document.panelSettings = assets.PanelSettings;
            document.visualTreeAsset = assets.GameUi;
            var layout = root.AddComponent<RestaurantLayout>()
                .Set("griddle", griddle)
                .Set("player", player)
                .SetArray("unlockables", unlockables, (element, item) =>
                {
                    element.FindPropertyRelative("recipeId").stringValue = item.recipeId;
                    element.FindPropertyRelative("target").objectReferenceValue = item.target;
                })
                .SetArray("props", props, (element, item) =>
                {
                    element.FindPropertyRelative("upgradeId").stringValue = item.upgradeId;
                    element.FindPropertyRelative("target").objectReferenceValue = item.target;
                });
            root.AddComponent<GameRoot>()
                .Set("foodLook", assets.FoodLook)
                .Set("kitchenAudio", audio)
                .Set("player", player)
                .Set("interactor", interactor)
                .Set("hand", hand)
                .Set("playerCamera", camera)
                .Set("customers", customers)
                .Set("layout", layout)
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
            Transform room = new GameObject("Room").transform;
            Box(room, "Kitchen floor", new Vector3(0, -0.05f, -0.7f), new Vector3(6, 0.1f, 3.4f), "FloorTile", "#C9BBA8");
            Box(room, "Shop floor", new Vector3(0, -0.05f, 3.5f), new Vector3(6, 0.1f, 5f), "FloorWood", "#A9744F");
            Box(room, "Back wall", new Vector3(0, 1.5f, -2.45f), new Vector3(6.2f, 3, 0.1f), "Wall", "#F1DEC0");
            Box(room, "Left wall", new Vector3(-3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f), "Wall", "#F1DEC0");
            Box(room, "Right wall", new Vector3(3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f), "Wall", "#F1DEC0");
            Box(room, "Front wall left", new Vector3(-1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f), "WallFront", "#D9785A");
            Box(room, "Front wall right", new Vector3(1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f), "WallFront", "#D9785A");
            Box(room, "Street", new Vector3(0, -0.08f, 9), new Vector3(20, 0.1f, 6), "Street", "#77777D");
            Box(room, "Counter", new Vector3(0, CounterHeight / 2, CounterZ), new Vector3(6, CounterHeight, 0.6f), "Counter", "#B5523B");
            Box(room, "Back bench", new Vector3(0, 0.44f, BackZ - 0.1f), new Vector3(5.9f, 0.88f, 0.9f), "Metal", "#A8B0B5");
            Box(room, "Side shelf", new Vector3(-2.65f, 0.4f, -0.4f), new Vector3(0.6f, 0.8f, 1.9f), "Shelf", "#8A5F41");
        }

        private CookingStation BuildGriddle()
        {
            Transform griddle = new GameObject("Griddle").transform;
            griddle.position = new Vector3(-0.4f, 0.88f, BackZ);
            Box(griddle, "Plate", new Vector3(0, 0.02f, 0), new Vector3(1.05f, 0.04f, 0.7f), "Iron", "#33363B");

            var slots = new List<CookingSlot>();
            for (int i = 0; i < 6; i++)
            {
                // Front row first, so early slots are the closest ones.
                var position = new Vector3((i % 3 - 1) * 0.33f, 0.045f, i < 3 ? 0.17f : -0.17f);
                slots.Add(Slot(griddle, $"Slot {i + 1}", position, new Vector3(0.31f, 0.12f, 0.31f), false, "patty"));
            }
            return griddle.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
        }

        private void BuildFryer()
        {
            Transform fryer = new GameObject("Fryer").transform;
            fryer.position = new Vector3(0.95f, 0.88f, BackZ);
            Box(fryer, "Tub", new Vector3(0, 0.05f, 0), new Vector3(0.8f, 0.1f, 0.6f), "Iron", "#33363B");
            Box(fryer, "Oil", new Vector3(0, 0.1f, 0), new Vector3(0.7f, 0.01f, 0.5f), "Oil", "#E8B23A");
            var slots = new[] { -0.18f, 0.18f }
                .Select(x => Slot(fryer, "Basket", new Vector3(x, 0.1f, 0), new Vector3(0.33f, 0.2f, 0.45f), false, "fries")).ToArray();
            fryer.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            unlockables.Add(("fries", fryer.gameObject));
        }

        private void BuildDrinkMachine()
        {
            Transform machine = new GameObject("Drink machine").transform;
            machine.position = new Vector3(2.1f, 0.88f, BackZ);
            Box(machine, "Body", new Vector3(0, 0.35f, -0.15f), new Vector3(0.6f, 0.7f, 0.3f), "Drink", "#3C7FC0");
            CookingSlot slot = Slot(machine, "Tap", new Vector3(0, 0.01f, 0.15f), new Vector3(0.45f, 0.4f, 0.3f), true, "soda");
            machine.gameObject.AddComponent<CookingStation>().SetArray("slots", new[] { slot });
            unlockables.Add(("soda", machine.gameObject));
        }

        private void BuildCrates()
        {
            var shelf = new Vector3(-2.6f, 0.8f, 0);
            Crate("patty", null, new Vector3(-1.45f, 0.88f, BackZ), "#D2423C");
            Crate("bun", null, shelf + Vector3.forward * 0.3f, "#E0A050");
            Crate("cheese", "cheeseburger", shelf + Vector3.back * 0.15f, "#FFC928");
            Crate("lettuce", "garden", shelf + Vector3.back * 0.6f, "#6CBF3C");
            Crate("tomato", "garden", shelf + Vector3.back * 1.05f, "#F0503C");
            Crate("fries", "fries", new Vector3(1.6f, 0.88f, BackZ), "#F6E3A0");
        }

        private void Crate(string ingredientId, string recipeId, Vector3 position, string color)
        {
            GameObject crate = Box(null, $"Crate {ingredientId}", position + Vector3.up * 0.11f, new Vector3(0.4f, 0.22f, 0.4f), "Crate", "#9C6B43");
            GameObject content = Box(null, "Content", position + Vector3.up * 0.225f, new Vector3(0.34f, 0.04f, 0.34f), $"Crate {ingredientId}", color);
            content.transform.SetParent(crate.transform, true);
            Transform spawn = Point(crate.transform, "Spawn", position + Vector3.up * 0.3f);
            crate.AddComponent<IngredientCrate>().Set("ingredientId", ingredientId).Set("spawnPoint", spawn);
            if (recipeId != null) unlockables.Add((recipeId, crate));
        }

        private void BuildBoards()
        {
            foreach (float x in new[] { -1.2f, 0f })
            {
                var position = new Vector3(x, CounterHeight + 0.015f, CounterZ - 0.08f);
                GameObject board = Point(null, "Assembly board", position).gameObject;
                var area = board.AddComponent<BoxCollider>();
                area.size = new Vector3(0.42f, 0.25f, 0.36f);
                area.center = Vector3.up * 0.11f;
                Box(board.transform, "Wood", Vector3.zero, new Vector3(0.42f, 0.03f, 0.36f), "Board", "#E8CFA0");
                Transform stackBase = Point(board.transform, "Stack", position + Vector3.up * 0.015f);
                board.AddComponent<AssemblyBoard>().Set("stackBase", stackBase);
            }
        }

        private ManagementComputer BuildSmallStations()
        {
            GameObject trash = Box(null, "Trash bin", new Vector3(2.7f, 0.35f, -0.7f), new Vector3(0.45f, 0.7f, 0.45f), "Trash", "#4F6B57");
            trash.AddComponent<TrashBin>();

            GameObject bell = Box(null, "Service bell", new Vector3(1.1f, CounterHeight + 0.05f, CounterZ - 0.1f), new Vector3(0.16f, 0.1f, 0.16f), "Gold", "#F2C230");
            bell.AddComponent<ServiceBell>();

            GameObject sign = Box(null, "Open sign", new Vector3(1.75f, CounterHeight + 0.2f, CounterZ - 0.1f), new Vector3(0.5f, 0.35f, 0.05f), "Sign", "#D93636");
            sign.AddComponent<OpenSign>().Set("sign", sign.GetComponent<Renderer>());

            GameObject desk = Box(null, "Computer", new Vector3(2.6f, CounterHeight + 0.22f, CounterZ - 0.05f), new Vector3(0.5f, 0.42f, 0.35f), "Computer", "#D8D2C0");
            GameObject screen = Box(null, "Screen", new Vector3(2.6f, CounterHeight + 0.24f, CounterZ - 0.23f), new Vector3(0.4f, 0.3f, 0.02f), "Screen", "#4FD08A");
            screen.transform.SetParent(desk.transform, true);
            return desk.AddComponent<ManagementComputer>();
        }

        /// <summary>Things that show the player what each shop upgrade bought.</summary>
        private void BuildShopProps()
        {
            Prop("sign", "Painted sign", new Vector3(0, 2.6f, 5.95f), new Vector3(2.6f, 0.6f, 0.08f), "SignBoard", "#F2C230");
            Prop("neon", "Neon", new Vector3(0, 2.15f, 5.9f), new Vector3(2.2f, 0.12f, 0.08f), "Neon", "#FF4FA3");
            Prop("flyers", "Flyers", new Vector3(-2.97f, 1.6f, 3f), new Vector3(0.03f, 0.9f, 1.4f), "Flyer", "#7AD0E8");
            GameObject chairs = Prop("chairs", "Waiting bench", new Vector3(2.6f, 0.25f, 4f), new Vector3(0.5f, 0.5f, 2.2f), "Bench", "#5A8FBF");
            chairs.name = "Waiting chairs";
        }

        private GameObject Prop(string upgradeId, string name, Vector3 position, Vector3 size, string material, string color)
        {
            GameObject prop = Box(null, name, position, size, material, color);
            props.Add((upgradeId, prop));
            return prop;
        }

        private static (PlayerController, PlayerInteractor, PlayerHand, Camera) BuildPlayer()
        {
            var body = new GameObject("Player") { tag = "Player" };
            body.transform.position = new Vector3(0, 0.05f, -0.5f);
            var controller = body.AddComponent<CharacterController>();
            controller.height = 1.75f;
            controller.radius = 0.25f;
            controller.center = Vector3.up * 0.9f;

            var head = new GameObject("Head") { tag = "MainCamera" };
            head.transform.SetParent(body.transform, false);
            head.transform.localPosition = Vector3.up * 1.62f;
            var camera = head.AddComponent<Camera>();
            camera.fieldOfView = 70;
            camera.nearClipPlane = 0.05f;
            camera.backgroundColor = new Color(0.55f, 0.8f, 0.95f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.GetUniversalAdditionalCameraData().antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            head.AddComponent<AudioListener>();
            Transform handAnchor = Point(head.transform, "Hand", head.transform.position + new Vector3(0.28f, -0.27f, 0.55f));

            var player = body.AddComponent<PlayerController>().Set("head", head.transform);
            var hand = body.AddComponent<PlayerHand>().Set("anchor", handAnchor);
            var interactor = body.AddComponent<PlayerInteractor>()
                .Set("eye", head.transform).Set("hand", hand).Set("controller", player);
            return (player, interactor, hand, camera);
        }

        private CustomerLine BuildCustomers()
        {
            var line = new GameObject("Customers");
            Transform door = Point(line.transform, "Door", new Vector3(0, 0, 7));
            Transform[] spots = Enumerable.Range(0, 4)
                .Select(i => Point(line.transform, $"Spot {i + 1}", new Vector3(-1.95f + i * 1.15f, 0, 1.75f))).ToArray();
            var colors = new (string id, string color)[]
            {
                ("neighbour", "#6FA8DC"), ("hurried", "#F0A040"), ("mr-bay", "#B8A8D8")
            };
            return line.AddComponent<CustomerLine>()
                .Set("avatarPrefab", BuildCustomerPrefab())
                .Set("door", door)
                .SetArray("spots", spots)
                .SetArray("colors", colors, (element, entry) =>
                {
                    element.FindPropertyRelative("customerId").stringValue = entry.id;
                    element.FindPropertyRelative("color").colorValue = KitchenAssets.ParseColor(entry.color);
                });
        }

        /// <summary>A bean with eyes and loose hands. It faces its own forward direction.</summary>
        private CustomerAvatar BuildCustomerPrefab()
        {
            var root = new GameObject("Customer");
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = Vector3.up * 0.85f;
            collider.height = 1.7f;
            collider.radius = 0.4f;

            Transform body = Point(root.transform, "Body", Vector3.zero);
            GameObject bean = Shape(PrimitiveType.Capsule, body, "Bean", new Vector3(0, 0.85f, 0), new Vector3(0.7f, 0.85f, 0.6f), "Customer", "#FFFFFF");
            foreach (float side in new[] { -1f, 1f })
            {
                Shape(PrimitiveType.Sphere, body, "Eye", new Vector3(side * 0.12f, 1.3f, 0.25f), Vector3.one * 0.14f, "EyeWhite", "#FFFFFF");
                Shape(PrimitiveType.Sphere, body, "Pupil", new Vector3(side * 0.12f, 1.3f, 0.31f), Vector3.one * 0.06f, "EyeBlack", "#1A1A1A");
                Shape(PrimitiveType.Sphere, body, "Hand", new Vector3(side * 0.45f, 0.8f, 0.12f), Vector3.one * 0.17f, "HandSkin", "#F2D0B0");
            }

            Transform bubble = Point(root.transform, "Bubble", new Vector3(0, 1.8f, 0));
            root.AddComponent<CustomerAvatar>()
                .Set("body", body).Set("skin", bean.GetComponent<Renderer>()).Set("bubbleAnchor", bubble);
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{KitchenAssets.Root}/Prefabs/Customer.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<CustomerAvatar>();
        }

        private KitchenAudio BuildAudio()
        {
            var root = new GameObject("Audio");
            AudioSource[] voices = Enumerable.Range(0, 8).Select(i =>
            {
                var voice = Point(root.transform, $"Voice {i + 1}", Vector3.zero).gameObject.AddComponent<AudioSource>();
                voice.playOnAwake = false;
                voice.spatialBlend = 0.6f;
                return voice;
            }).ToArray();
            return root.AddComponent<KitchenAudio>().SetArray("voices", voices).SetArray("sizzles", sizzles);
        }

        private CookingSlot Slot(Transform parent, string name, Vector3 localPosition, Vector3 clickSize, bool feedsItself, string ingredientId)
        {
            Transform slot = Point(parent, name, parent.position + localPosition);
            var area = slot.gameObject.AddComponent<BoxCollider>();
            area.size = clickSize;
            area.center = Vector3.up * clickSize.y / 2;
            Box(slot, "Mark", new Vector3(0, -0.003f, 0), new Vector3(0.26f, 0.004f, 0.26f), "SlotMark", "#55595F");

            var sizzle = slot.gameObject.AddComponent<AudioSource>();
            sizzle.playOnAwake = false;
            sizzle.loop = true;
            sizzle.spatialBlend = 0.8f;
            sizzles.Add(sizzle);

            return slot.gameObject.AddComponent<CookingSlot>()
                .SetArray("acceptedIngredientIds", new[] { ingredientId }, (element, id) => element.stringValue = id)
                .Set("feedsItself", feedsItself)
                .Set("smoke", BuildSmoke(slot))
                .Set("sizzle", sizzle);
        }

        /// <summary>Small round puffs, so no transparent material is needed.</summary>
        private ParticleSystem BuildSmoke(Transform parent)
        {
            var smoke = Point(parent, "Smoke", parent.position + Vector3.up * 0.05f).gameObject.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = smoke.main;
            main.startLifetime = 1.1f;
            main.startSpeed = 0.5f;
            main.startSize = 0.045f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            ParticleSystem.EmissionModule emission = smoke.emission;
            emission.rateOverTime = 0;
            ParticleSystem.ShapeModule shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12;
            shape.radius = 0.05f;
            shape.rotation = new Vector3(-90, 0, 0);
            ParticleSystem.SizeOverLifetimeModule size = smoke.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0.4f), new Keyframe(0.4f, 1), new Keyframe(1, 0)));
            var renderer = smoke.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            renderer.sharedMaterial = assets.Smoke;
            return smoke;
        }

        private GameObject Box(Transform parent, string name, Vector3 localPosition, Vector3 size, string material, string color) =>
            Shape(PrimitiveType.Cube, parent, name, localPosition, size, material, color, keepCollider: !(parent != null && parent.GetComponent<BoxCollider>()));

        private GameObject Shape(PrimitiveType type, Transform parent, string name, Vector3 localPosition, Vector3 size,
            string material, string color, bool keepCollider = false)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = localPosition;
            shape.transform.localScale = size;
            shape.GetComponent<Renderer>().sharedMaterial = assets.Material(material, color);
            if (!keepCollider) Object.DestroyImmediate(shape.GetComponent<Collider>());
            return shape;
        }

        private static Transform Point(Transform parent, string name, Vector3 worldPosition)
        {
            Transform point = new GameObject(name).transform;
            point.SetParent(parent, false);
            point.position = worldPosition;
            return point;
        }

        private static void AddToBuildSettings()
        {
            IEnumerable<EditorBuildSettingsScene> others = EditorBuildSettings.scenes.Where(scene => scene.path != ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) }.Concat(others).ToArray();
        }
    }
}
