using System.Collections.Generic;
using System.Linq;
using CookingJourney.Game;
using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The bricks both builders share: models, colliders, cooking slots, crates, and the list of what shows when.</summary>
    public sealed class SceneKit
    {
        public const int LastStage = 3;
        public const float BenchHeight = 0.88f;
        public const float BackZ = -1.75f;

        public KitchenAssets Assets { get; } = new KitchenAssets();
        public List<StageObject> StageObjects { get; } = new List<StageObject>();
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

        /// <summary>Places a model from ArtSource. Models have no colliders.</summary>
        public static GameObject Model(string name, Transform parent, Vector3 position, float yaw = 0)
        {
            var model = (GameObject)PrefabUtility.InstantiatePrefab(KitchenAssets.Model(name));
            model.transform.SetParent(parent, false);
            model.transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
            return model;
        }

        /// <summary>An invisible wall, floor or piece of furniture that stops the player, food and the view ray.</summary>
        public static void Solid(Transform parent, string name, Vector3 center, Vector3 size) =>
            Point(parent, name, center).gameObject.AddComponent<BoxCollider>().size = size;

        /// <summary>An object the player can click, with a model and a box around it.</summary>
        public static GameObject Station(string name, string model, Vector3 position, Vector3 boxCenter, Vector3 boxSize, float yaw = 0)
        {
            GameObject station = Point(null, name, position).gameObject;
            var area = station.AddComponent<BoxCollider>();
            area.center = boxCenter;
            area.size = boxSize;
            Model(model, station.transform, position, yaw);
            return station;
        }

        public static void Spin(Transform part, Vector3 degreesPerSecond) => part.gameObject.AddComponent<Spinner>()
            .Set("degreesPerSecond", property => property.vector3Value = degreesPerSecond);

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
            Model($"griddle_{columns}", griddle, position);
            CookingSlot[] slots = Enumerable.Range(0, columns * 2).Select(i =>
            {
                var offset = new Vector3((i % columns - (columns - 1) / 2f) * spacing, 0.045f, i < columns ? 0.17f : -0.17f);
                CookingSlot slot = Slot(griddle, $"Slot {i + 1}", offset, new Vector3(0.31f, 0.12f, 0.31f), "Sizzle", false, "patty", "sausage");
                Model("slot_mark", slot.transform, slot.transform.position);
                return slot;
            }).ToArray();
            CookingStation station = griddle.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            Griddles.Add(station);
            return station;
        }

        public GameObject Fryer(Vector3 position)
        {
            Transform fryer = Point(null, "Fryer", position);
            Model("fryer", fryer, position);
            CookingSlot[] slots = new[] { -0.18f, 0.18f }.Select(x => Slot(fryer, "Basket", new Vector3(x, 0.1f, 0),
                new Vector3(0.33f, 0.2f, 0.45f), "Fry", false, "fries", "long-fries", "cosmic-fries")).ToArray();
            fryer.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            return fryer.gameObject;
        }

        public CookingSlot Slot(Transform parent, string name, Vector3 localPosition, Vector3 clickSize, string cookingSound, bool feedsItself, params string[] ingredientIds)
        {
            Transform slot = Point(parent, name, parent.position + localPosition);
            var area = slot.gameObject.AddComponent<BoxCollider>();
            area.size = clickSize;
            area.center = Vector3.up * clickSize.y / 2;

            AudioSource sizzle = Loop(slot.gameObject, cookingSound);

            return slot.gameObject.AddComponent<CookingSlot>()
                .SetArray("acceptedIngredientIds", ingredientIds, (element, id) => element.stringValue = id)
                .Set("feedsItself", feedsItself)
                .Set("smoke", Smoke(slot, slot.position + Vector3.up * 0.05f, 0.045f))
                .Set("sizzle", sizzle);
        }

        /// <summary>A sound from one place that goes on until it is stopped.</summary>
        private static AudioSource Loop(GameObject owner, string effect)
        {
            var source = owner.AddComponent<AudioSource>();
            source.clip = AudioAssets.Effect(effect);
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0.85f;
            return source;
        }

        /// <param name="yaw">Turns the label towards the player.</param>
        public static GameObject Crate(string ingredientId, Vector3 position, float yaw = 0)
        {
            GameObject crate = Station($"Crate {ingredientId}", $"crate_{ingredientId.Replace('-', '_')}", position,
                Vector3.up * 0.12f, new Vector3(0.4f, 0.24f, 0.4f), yaw);
            Transform spawn = Point(crate.transform, "Spawn", position + Vector3.up * 0.3f);
            crate.AddComponent<IngredientCrate>().Set("ingredientId", ingredientId).Set("spawnPoint", spawn);
            return crate;
        }

        public static GameObject Board(Vector3 position)
        {
            GameObject board = Station("Assembly board", "board", position, Vector3.up * 0.11f, new Vector3(0.42f, 0.25f, 0.36f));
            board.AddComponent<AssemblyBoard>().Set("stackBase", Point(board.transform, "Stack", position + Vector3.up * 0.016f));
            return board;
        }

        public void Machine(string id, int firstStage, Vector3 position, Vector3 size, Vector3 spin)
        {
            GameObject machine = Station($"Machine {id}", id.Replace('-', '_'), position, Vector3.up * size.y / 2, size);
            Transform root = machine.transform;
            Transform model = root.GetChild(0);
            Transform spinningPart = model.Find("Spin");
            Spin(spinningPart, spin);
            MachineStation station = machine.AddComponent<MachineStation>()
                .Set("machineId", id)
                .Set("model", model)
                .Set("spinner", spinningPart.GetComponent<Spinner>())
                .Set("hum", Loop(machine, "Machine"))
                .Set("outlet", Point(root, "Outlet", position + new Vector3(0, size.y * 0.6f, size.z / 2 + 0.2f)))
                .Set("smoke", Smoke(root, position + Vector3.up * (size.y + 0.1f), 0.16f));
            Machines.Add(station);
            Show(machine, from: firstStage, upgrade: id);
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
            string[] models = { "table_diner", "table_diner", "table_complex", "table_space" };
            Vector3 place = position + new Vector3(0, 0, -0.75f);
            for (int stage = firstStage; stage <= LastStage; stage++)
            {
                GameObject table = Model(models[stage], null, place);
                table.name = $"Table {Spots.Count} act {stage + 1}";
                Show(table, stage, stage, minSpots: Spots.Count);
            }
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
