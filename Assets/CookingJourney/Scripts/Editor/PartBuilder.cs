using System.Collections.Generic;
using System.Linq;
using CookingJourney.Game;
using UnityEditor;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>
    /// Builds one prefab of the restaurant. Everything it makes becomes a child of the prefab,
    /// and what the game has to find later goes into its <see cref="RestaurantPart"/>.
    /// </summary>
    public sealed class PartBuilder
    {
        public const float BenchHeight = 0.88f;
        public const float BackZ = -1.75f;

        private readonly RestaurantPart part;
        private readonly Material smokeMaterial;
        private readonly List<StageObject> conditions = new List<StageObject>();
        private readonly List<CookingStation> griddles = new List<CookingStation>();
        private readonly List<MachineStation> machines = new List<MachineStation>();
        private readonly List<Transform> spots = new List<Transform>();

        public Transform Root => part.transform;

        public PartBuilder(string name, Material smokeMaterial)
        {
            part = new GameObject(name).AddComponent<RestaurantPart>();
            this.smokeMaterial = smokeMaterial;
        }

        /// <summary>Writes the prefab and removes the original from the scene.</summary>
        public RestaurantPart Save(string folder)
        {
            part
                .SetArray("griddles", griddles)
                .SetArray("machines", machines)
                .SetArray("spots", spots)
                .SetArray("conditions", conditions, (element, item) =>
                {
                    element.FindPropertyRelative("target").objectReferenceValue = item.target;
                    element.FindPropertyRelative("recipeId").stringValue = item.recipeId;
                    element.FindPropertyRelative("upgradeId").stringValue = item.upgradeId;
                    element.FindPropertyRelative("minSpots").intValue = item.minSpots;
                });
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(Root.gameObject, $"{folder}/{Root.name}.prefab");
            Object.DestroyImmediate(Root.gameObject);
            return prefab.GetComponent<RestaurantPart>();
        }

        /// <summary>Shows an object only with a dish, an upgrade or enough customer spots.</summary>
        public GameObject ShowWith(GameObject target, string recipe = null, string upgrade = null, int minSpots = 0)
        {
            conditions.Add(new StageObject { target = target, recipeId = recipe, upgradeId = upgrade, minSpots = minSpots });
            return target;
        }

        public GameObject Model(string name, Vector3 position = default, float yaw = 0) => SceneKit.Model(name, Root, position, yaw);

        public void Solid(string name, Vector3 center, Vector3 size) => SceneKit.Solid(Root, name, center, size);

        /// <summary>What a shop upgrade adds for the player to look at.</summary>
        public Transform Prop(string upgradeId, string model, Vector3 position, float yaw = 0)
        {
            GameObject prop = ShowWith(Model(model, position, yaw), upgrade: upgradeId);
            prop.name = $"Prop {upgradeId}";
            return prop.transform;
        }

        public void SpinningProp(string upgradeId, string model, Vector3 position, float yaw, Vector3 spin) =>
            SceneKit.Spin(Prop(upgradeId, model, position, yaw).Find("Spin"), spin);

        /// <summary>An object the player can click, with a model and a box around it.</summary>
        public GameObject Station(string name, string model, Vector3 position, Vector3 boxCenter, Vector3 boxSize, float yaw = 0)
        {
            GameObject station = SceneKit.Point(Root, name, position).gameObject;
            var area = station.AddComponent<BoxCollider>();
            area.center = boxCenter;
            area.size = boxSize;
            SceneKit.Model(model, station.transform, position, yaw);
            return station;
        }

        /// <summary>The front row is filled first, so early slots are the closest ones.</summary>
        public void Griddle(string name, Vector3 position, int columns)
        {
            const float spacing = 0.33f;
            Transform griddle = SceneKit.Point(Root, name, position);
            SceneKit.Model($"griddle_{columns}", griddle, position);
            CookingSlot[] slots = Enumerable.Range(0, columns * 2).Select(i =>
            {
                var offset = new Vector3((i % columns - (columns - 1) / 2f) * spacing, 0.045f, i < columns ? 0.17f : -0.17f);
                CookingSlot slot = Slot(griddle, $"Slot {i + 1}", offset, new Vector3(0.31f, 0.12f, 0.31f), "Sizzle", false, "patty", "sausage");
                SceneKit.Model("slot_mark", slot.transform, slot.transform.position);
                return slot;
            }).ToArray();
            griddles.Add(griddle.gameObject.AddComponent<CookingStation>().SetArray("slots", slots));
        }

        public GameObject Fryer(Vector3 position)
        {
            Transform fryer = SceneKit.Point(Root, "Fryer", position);
            SceneKit.Model("fryer", fryer, position);
            CookingSlot[] slots = new[] { -0.18f, 0.18f }.Select(x => Slot(fryer, "Basket", new Vector3(x, 0.1f, 0),
                new Vector3(0.33f, 0.2f, 0.45f), "Fry", false, "fries", "long-fries", "cosmic-fries")).ToArray();
            fryer.gameObject.AddComponent<CookingStation>().SetArray("slots", slots);
            return fryer.gameObject;
        }

        public CookingSlot Slot(Transform parent, string name, Vector3 localPosition, Vector3 clickSize, string cookingSound,
            bool feedsItself, params string[] ingredientIds)
        {
            Transform slot = SceneKit.Point(parent, name, parent.position + localPosition);
            var area = slot.gameObject.AddComponent<BoxCollider>();
            area.size = clickSize;
            area.center = Vector3.up * clickSize.y / 2;
            AudioSource sizzle = SceneKit.Loop(slot.gameObject, cookingSound);
            return slot.gameObject.AddComponent<CookingSlot>()
                .SetArray("acceptedIngredientIds", ingredientIds, (element, id) => element.stringValue = id)
                .Set("feedsItself", feedsItself)
                .Set("smoke", SceneKit.Smoke(slot, slot.position + Vector3.up * 0.05f, 0.045f, smokeMaterial))
                .Set("sizzle", sizzle);
        }

        /// <param name="yaw">Turns the label towards the player.</param>
        public GameObject Crate(string ingredientId, Vector3 position, float yaw = 0)
        {
            GameObject crate = Station($"Crate {ingredientId}", $"crate_{ingredientId.Replace('-', '_')}", position,
                Vector3.up * 0.12f, new Vector3(0.4f, 0.24f, 0.4f), yaw);
            Transform spawn = SceneKit.Point(crate.transform, "Spawn", position + Vector3.up * 0.3f);
            crate.AddComponent<IngredientCrate>().Set("ingredientId", ingredientId).Set("spawnPoint", spawn);
            return crate;
        }

        /// <summary>A crate on the back bench that comes with a dish.</summary>
        public void BenchCrate(string ingredientId, float x, string recipe) =>
            ShowWith(Crate(ingredientId, new Vector3(x, BenchHeight, BackZ)), recipe: recipe);

        public void Board(Vector3 position)
        {
            GameObject board = Station("Assembly board", "board", position, Vector3.up * 0.11f, new Vector3(0.42f, 0.25f, 0.36f));
            board.AddComponent<AssemblyBoard>().Set("stackBase", SceneKit.Point(board.transform, "Stack", position + Vector3.up * 0.016f));
        }

        public void Machine(string id, Vector3 position, Vector3 size, Vector3 spin)
        {
            GameObject machine = Station($"Machine {id}", id.Replace('-', '_'), position, Vector3.up * size.y / 2, size);
            Transform root = machine.transform;
            Transform model = root.GetChild(0);
            Transform spinningPart = model.Find("Spin");
            SceneKit.Spin(spinningPart, spin);
            machines.Add(machine.AddComponent<MachineStation>()
                .Set("machineId", id)
                .Set("model", model)
                .Set("spinner", spinningPart.GetComponent<Spinner>())
                .Set("hum", SceneKit.Loop(machine, "Machine"))
                .Set("outlet", SceneKit.Point(root, "Outlet", position + new Vector3(0, size.y * 0.6f, size.z / 2 + 0.2f)))
                .Set("smoke", SceneKit.Smoke(root, position + Vector3.up * (size.y + 0.1f), 0.16f, smokeMaterial)));
            ShowWith(machine, upgrade: id);
        }

        /// <summary>A place for one customer, who looks at the kitchen.</summary>
        public void Spot(int number, Vector3 position)
        {
            Transform spot = SceneKit.Point(Root, $"Spot {number}", position);
            spot.rotation = Quaternion.LookRotation(Vector3.back);
            spots.Add(spot);
        }
    }
}
