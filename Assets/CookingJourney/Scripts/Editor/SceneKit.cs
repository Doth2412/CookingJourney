using System.Collections.Generic;
using System.Linq;
using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The bricks both builders share: boxes, cooking slots, crates, and the list of what shows when.</summary>
    public sealed class SceneKit
    {
        public const int LastStage = 3;
        public const float BenchHeight = 0.88f;
        public const float BackZ = -1.75f;

        public KitchenAssets Assets { get; } = new KitchenAssets();
        public List<StageObject> StageObjects { get; } = new List<StageObject>();
        public List<AudioSource> Sizzles { get; } = new List<AudioSource>();
        public List<CookingStation> Griddles { get; } = new List<CookingStation>();
        public List<Transform> Spots { get; } = new List<Transform>();
        public List<MachineStation> Machines { get; } = new List<MachineStation>();

        /// <summary>Shows an object only in some acts, and only with a dish or an upgrade when one is named.</summary>
        public GameObject Show(GameObject target, int from = 0, int to = LastStage, string recipe = null, string upgrade = null, int minSpots = 0)
        {
            StageObjects.Add(new StageObject
            {
                target = target, firstStage = from, lastStage = to, recipeId = recipe, upgradeId = upgrade, minSpots = minSpots
            });
            return target;
        }

        public GameObject Box(Transform parent, string name, Vector3 localPosition, Vector3 size, string material, string color) =>
            Shape(PrimitiveType.Cube, parent, name, localPosition, size, material, color,
                keepCollider: parent == null || parent.GetComponent<BoxCollider>() == null);

        public GameObject Shape(PrimitiveType type, Transform parent, string name, Vector3 localPosition, Vector3 size,
            string material, string color, bool keepCollider = false)
        {
            GameObject shape = GameObject.CreatePrimitive(type);
            shape.name = name;
            shape.transform.SetParent(parent, false);
            shape.transform.localPosition = localPosition;
            shape.transform.localScale = size;
            shape.GetComponent<Renderer>().sharedMaterial = Assets.Material(material, color);
            if (!keepCollider) Object.DestroyImmediate(shape.GetComponent<Collider>());
            return shape;
        }

        public static Transform Point(Transform parent, string name, Vector3 worldPosition)
        {
            Transform point = new GameObject(name).transform;
            point.SetParent(parent, false);
            point.position = worldPosition;
            return point;
        }

        /// <summary>Keeps the player inside. Nobody sees it.</summary>
        public static void Barrier(Transform parent, Vector3 center, Vector3 size)
        {
            Transform barrier = Point(parent, "Barrier", center);
            barrier.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
            barrier.gameObject.AddComponent<BoxCollider>().size = size;
        }

        /// <summary>The front row is filled first, so early slots are the closest ones.</summary>
        public CookingStation Griddle(string name, Vector3 position, int columns)
        {
            const float spacing = 0.33f;
            Transform griddle = Point(null, name, position);
            Box(griddle, "Plate", new Vector3(0, 0.02f, 0), new Vector3(columns * spacing + 0.06f, 0.04f, 0.7f), "Iron", "#33363B");
            CookingSlot[] slots = Enumerable.Range(0, columns * 2).Select(i =>
            {
                var offset = new Vector3((i % columns - (columns - 1) / 2f) * spacing, 0.045f, i < columns ? 0.17f : -0.17f);
                return Slot(griddle, $"Slot {i + 1}", offset, new Vector3(0.31f, 0.12f, 0.31f), false, "patty", "sausage");
            }).ToArray();
            CookingStation station = griddle.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            Griddles.Add(station);
            return station;
        }

        public GameObject Fryer(Vector3 position)
        {
            Transform fryer = Point(null, "Fryer", position);
            Box(fryer, "Tub", new Vector3(0, 0.05f, 0), new Vector3(0.8f, 0.1f, 0.6f), "Iron", "#33363B");
            Box(fryer, "Oil", new Vector3(0, 0.1f, 0), new Vector3(0.7f, 0.01f, 0.5f), "Oil", "#E8B23A");
            CookingSlot[] slots = new[] { -0.18f, 0.18f }.Select(x => Slot(fryer, "Basket", new Vector3(x, 0.1f, 0),
                new Vector3(0.33f, 0.2f, 0.45f), false, "fries", "long-fries", "cosmic-fries")).ToArray();
            fryer.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            return fryer.gameObject;
        }

        public CookingSlot Slot(Transform parent, string name, Vector3 localPosition, Vector3 clickSize, bool feedsItself, params string[] ingredientIds)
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
            Sizzles.Add(sizzle);

            return slot.gameObject.AddComponent<CookingSlot>()
                .SetArray("acceptedIngredientIds", ingredientIds, (element, id) => element.stringValue = id)
                .Set("feedsItself", feedsItself)
                .Set("smoke", Smoke(slot, slot.position + Vector3.up * 0.05f, 0.045f))
                .Set("sizzle", sizzle);
        }

        public GameObject Crate(string ingredientId, Vector3 position, string color)
        {
            GameObject crate = Box(null, $"Crate {ingredientId}", position + Vector3.up * 0.11f, new Vector3(0.4f, 0.22f, 0.4f), "Crate", "#9C6B43");
            GameObject content = Box(null, "Content", position + Vector3.up * 0.225f, new Vector3(0.34f, 0.04f, 0.34f), $"Crate {ingredientId}", color);
            content.transform.SetParent(crate.transform, true);
            Transform spawn = Point(crate.transform, "Spawn", position + Vector3.up * 0.3f);
            crate.AddComponent<IngredientCrate>().Set("ingredientId", ingredientId).Set("spawnPoint", spawn);
            return crate;
        }

        public GameObject Board(Vector3 position)
        {
            GameObject board = Point(null, "Assembly board", position).gameObject;
            var area = board.AddComponent<BoxCollider>();
            area.size = new Vector3(0.42f, 0.25f, 0.36f);
            area.center = Vector3.up * 0.11f;
            Box(board.transform, "Wood", Vector3.zero, new Vector3(0.42f, 0.03f, 0.36f), "Board", "#E8CFA0");
            board.AddComponent<AssemblyBoard>().Set("stackBase", Point(board.transform, "Stack", position + Vector3.up * 0.015f));
            return board;
        }

        public void Machine(string id, int firstStage, Vector3 position, Vector3 size, string color)
        {
            Transform root = Point(null, $"Machine {id}", position);
            var area = root.gameObject.AddComponent<BoxCollider>();
            area.size = size;
            area.center = Vector3.up * size.y / 2;
            Transform model = Point(root, "Model", position);
            Shape(PrimitiveType.Cube, model, "Body", new Vector3(0, size.y / 2, 0), size, $"Machine {id}", color);
            Shape(PrimitiveType.Cylinder, model, "Chimney", new Vector3(size.x * 0.25f, size.y + 0.15f, 0), new Vector3(0.18f, 0.18f, 0.18f), "Iron", "#33363B");
            Shape(PrimitiveType.Cube, model, "Hatch", new Vector3(0, size.y * 0.6f, size.z / 2), new Vector3(size.x * 0.6f, 0.25f, 0.04f), "Screen", "#4FD08A");
            MachineStation station = root.gameObject.AddComponent<MachineStation>()
                .Set("machineId", id)
                .Set("model", model)
                .Set("outlet", Point(root, "Outlet", position + new Vector3(0, size.y * 0.6f, size.z / 2 + 0.2f)))
                .Set("smoke", Smoke(root, position + Vector3.up * (size.y + 0.3f), 0.16f));
            Machines.Add(station);
            Show(root.gameObject, from: firstStage, upgrade: id);
        }

        /// <summary>A customer spot that looks at the kitchen, with a table once people sit down.</summary>
        public void Spot(Transform parent, Vector3 position)
        {
            Transform spot = Point(parent, $"Spot {Spots.Count + 1}", position);
            spot.rotation = Quaternion.LookRotation(Vector3.back);
            Spots.Add(spot);
        }

        public void Table(Transform parent, Vector3 position, int firstStage)
        {
            Spot(parent, position);
            Transform table = Point(null, $"Table {Spots.Count}", position + new Vector3(0, 0, -0.75f));
            Shape(PrimitiveType.Cylinder, table, "Top", new Vector3(0, 0.7f, 0), new Vector3(0.9f, 0.03f, 0.9f), "Table", "#F0E0C0");
            Shape(PrimitiveType.Cylinder, table, "Leg", new Vector3(0, 0.35f, 0), new Vector3(0.12f, 0.35f, 0.12f), "Iron", "#33363B");
            Show(table.gameObject, from: firstStage, minSpots: Spots.Count);
        }

        /// <summary>Small round puffs, so no transparent material is needed.</summary>
        public ParticleSystem Smoke(Transform parent, Vector3 position, float puffSize)
        {
            ParticleSystem smoke = Particles(Point(parent, "Smoke", position).gameObject);
            ParticleSystem.MainModule main = smoke.main;
            main.playOnAwake = false;
            main.startLifetime = 1.1f;
            main.startSpeed = 0.5f;
            main.startSize = puffSize;
            main.startColor = new Color(0.25f, 0.25f, 0.25f);
            ParticleSystem.ShapeModule shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 12;
            shape.radius = 0.05f;
            shape.rotation = new Vector3(-90, 0, 0);
            ParticleSystem.SizeOverLifetimeModule size = smoke.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 0.4f), new Keyframe(0.4f, 1), new Keyframe(1, 0)));
            return smoke;
        }

        /// <summary>A world-space particle system that only emits when told to.</summary>
        public ParticleSystem Particles(GameObject target)
        {
            var particles = target.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = particles.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 1000;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0;
            var renderer = particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
            renderer.sharedMaterial = Assets.Smoke;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return particles;
        }
    }
}
