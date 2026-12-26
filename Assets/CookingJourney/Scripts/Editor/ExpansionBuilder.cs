using System.Linq;
using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>Everything that acts two to four add around the first kitchen, which never moves.</summary>
    public sealed class ExpansionBuilder
    {
        private readonly SceneKit kit;

        public ExpansionBuilder(SceneKit kit) => this.kit = kit;

        /// <summary>One entrance per act.</summary>
        public Vector3[] Doors { get; } =
        {
            new Vector3(0, 0, 7), new Vector3(0, 0, 13), new Vector3(0, 0, 21), new Vector3(0, 0, 40)
        };

        public CodeBoard CodeBoard { get; private set; }

        public void Build()
        {
            BuildRestaurant();
            BuildComplex();
            BuildMegastructure();
            BuildKitchenWing();
            BuildMachines();
            BuildSeats();
            BuildShopProps();
        }

        private void BuildRestaurant()
        {
            Transform room = Stage("Restaurant", 1, 1);
            Hall(room, halfWidth: 7, front: 11, height: 3.6f, wall: "#EBCFA8", floor: "#A9744F");
            kit.Box(room, "Street", new Vector3(0, -0.08f, 15), new Vector3(30, 0.1f, 8), "Street", "#77777D");
        }

        private void BuildComplex()
        {
            Transform room = Stage("Complex", 2, 2);
            Hall(room, halfWidth: 12, front: 18.5f, height: 7, wall: "#C9D3DE", floor: "#8E9BA8");
            Transform floor = kit.Show(new GameObject("Second floor"), from: 2, to: 2, upgrade: "second-floor").transform;
            kit.Box(floor, "Balcony", new Vector3(0, 3.1f, 15.6f), new Vector3(20, 0.2f, 3.4f), "Balcony", "#6C7A89");
            for (int i = 0; i < 5; i++)
                kit.Box(floor, "Pillar", new Vector3(-9 + i * 4.5f, 1.5f, 14.2f), new Vector3(0.3f, 3, 0.3f), "Balcony", "#6C7A89");

            GameObject chart = kit.Show(new GameObject("Robot chart"), from: 2);
            kit.Box(chart.transform, "Panel", new Vector3(-1.9f, 2.25f, -2.38f), new Vector3(2.1f, 1.15f, 0.05f), "Chart", "#1D2B3A");
            Transform label = SceneKit.Point(chart.transform, "Text", new Vector3(-1.9f, 2.25f, -2.34f));
            label.rotation = Quaternion.LookRotation(Vector3.back);
            var text = label.gameObject.AddComponent<TextMesh>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.anchor = TextAnchor.MiddleCenter;
            text.characterSize = 0.018f;
            text.fontSize = 72;
            text.color = new Color(0.5f, 1, 0.7f);
            CodeBoard = chart.AddComponent<CodeBoard>().Set("text", text);
        }

        private void BuildMegastructure()
        {
            Transform space = Stage("Megastructure", 3, 3);
            kit.Box(space, "Kitchen deck", new Vector3(0, -0.06f, -0.7f), new Vector3(36, 0.1f, 3.6f), "Deck", "#3A3F5C");
            kit.Box(space, "Deck", new Vector3(0, -0.06f, 18.5f), new Vector3(36, 0.1f, 35), "Deck", "#3A3F5C");
            kit.Box(space, "Back wall", new Vector3(0, 1.5f, -2.5f), new Vector3(36, 3, 0.1f), "SpaceWall", "#52597F");
            Bounds(space, 17.5f, 35);
            var random = new System.Random(4);
            for (int i = 0; i < 160; i++)
            {
                float angle = (float)random.NextDouble() * 360;
                float height = (float)random.NextDouble() * 75 - 5;
                Vector3 position = Quaternion.Euler(-height, angle, 0) * Vector3.forward * 150;
                kit.Shape(PrimitiveType.Sphere, space, "Star", position, Vector3.one * (0.3f + (float)random.NextDouble()), "Star", "#FFFFFF");
            }
            kit.Shape(PrimitiveType.Sphere, space, "Planet", new Vector3(-45, 25, 100), Vector3.one * 35, "Planet", "#E08A4A");
            kit.Shape(PrimitiveType.Cylinder, space, "Planet ring", new Vector3(-45, 25, 100), new Vector3(60, 0.3f, 60), "Ring", "#E8D0A0")
                .transform.rotation = Quaternion.Euler(20, 0, 15);
        }

        /// <summary>To the right of the first kitchen: a second griddle, and shelves for everything new.</summary>
        private void BuildKitchenWing()
        {
            Transform wing = Stage("Kitchen wing", 1, SceneKit.LastStage);
            kit.Box(wing, "Bench", new Vector3(5, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(3.9f, 0.88f, 0.9f), "Metal", "#A8B0B5");
            kit.Griddle("Griddle 2", new Vector3(3.8f, SceneKit.BenchHeight, SceneKit.BackZ), 3);
            WingCrate("patty", 4.75f, 1, null, "#D2423C");
            WingCrate("sausage", 5.3f, 1, "hot-dog", "#D8705A");
            WingCrate("bacon", 5.85f, 1, "bacon-burger", "#B5402F");
            WingCrate("shake", 6.4f, 1, "shake", "#F7B7D0");

            Transform farWing = Stage("Far wing", 2, SceneKit.LastStage);
            kit.Box(farWing, "Bench", new Vector3(9.4f, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(4.9f, 0.88f, 0.9f), "Metal", "#A8B0B5");
            kit.Show(kit.Fryer(new Vector3(7.5f, SceneKit.BenchHeight, SceneKit.BackZ)), from: 2, recipe: "long-fries");
            WingCrate("long-fries", 8.2f, 2, "long-fries", "#FFE27A");
            WingCrate("glow", 8.75f, 2, "glow-burger", "#7CFF3A");
            WingCrate("mystery", 9.3f, 2, "mystery-burger", "#8A4FD0");
            WingCrate("cosmic-fries", 9.85f, 3, "cosmic-fries", "#B58CFF");
            WingCrate("antigrav", 10.4f, 3, "zero-g", "#6FE8FF");
            WingCrate("black-hole", 10.95f, 3, "black-hole", "#15101F");

            kit.Box(farWing, "Assembly counter", new Vector3(6.6f, 0.5f, 0.9f), new Vector3(3.2f, 1, 0.6f), "Counter", "#B5523B");
            for (int i = 0; i < 4; i++) kit.Show(kit.Board(new Vector3(5.45f + i * 0.75f, 1.015f, 0.82f)), from: 2);

            Transform leftWing = Stage("Left wing", 2, SceneKit.LastStage);
            kit.Box(leftWing, "Bench", new Vector3(-4.9f, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(3, 0.88f, 0.9f), "Metal", "#A8B0B5");
            kit.Griddle("Griddle 3", new Vector3(-4.9f, SceneKit.BenchHeight, SceneKit.BackZ), 6);
        }

        private void WingCrate(string ingredientId, float x, int stage, string recipe, string color) =>
            kit.Show(kit.Crate(ingredientId, new Vector3(x, SceneKit.BenchHeight, SceneKit.BackZ), color), from: stage, recipe: recipe);

        private void BuildMachines()
        {
            kit.Machine("auto-fryer", 1, new Vector3(-4, 0, 0.3f), new Vector3(0.8f, 1.3f, 0.7f), "#E8A33A");
            kit.Machine("helper", 1, new Vector3(-5.6f, 0, 0.3f), new Vector3(0.7f, 1.5f, 0.6f), "#6FBF73");
            kit.Machine("conveyor", 2, new Vector3(-7.6f, 0, 0.3f), new Vector3(1.4f, 1.1f, 0.8f), "#5B7FB5");
            kit.Machine("robot", 2, new Vector3(-9.6f, 0, 0.3f), new Vector3(0.9f, 1.9f, 0.7f), "#C0C6CC");
            kit.Machine("clone", 3, new Vector3(-11.4f, 0, 0.3f), new Vector3(0.7f, 1.7f, 0.6f), "#D98CB3");
            kit.Machine("endless-line", 3, new Vector3(-13.6f, 0, 0.3f), new Vector3(2.2f, 1.4f, 1), "#8C6FD9");
        }

        private void BuildSeats()
        {
            Transform seats = new GameObject("Customer spots").transform;
            for (int i = 0; i < 4; i++) kit.Spot(seats, new Vector3(-1.95f + i * 1.15f, 0, 1.75f));
            Row(seats, 6, -5, 2, 4.8f, 0, 1);
            Row(seats, 4, -4.5f, 3, 7.8f, 0, 1);
            Row(seats, 8, -9.1f, 2.6f, 10.8f, 0, 2);
            foreach (float x in Enumerable.Range(0, 6).Select(i => -7.5f + i * 3)) Balcony(seats, x);
            Row(seats, 10, -13.5f, 3, 20, 0, 3);
            for (int i = 0; i < 6; i++) Saucer(seats, new Vector3(-12.5f + i * 5, 4.5f, 26));
        }

        private void Row(Transform parent, int count, float startX, float step, float z, float y, int stage)
        {
            for (int i = 0; i < count; i++) kit.Table(parent, new Vector3(startX + i * step, y, z), stage);
        }

        /// <summary>In act three these seats are upstairs. In space the same seats float.</summary>
        private void Balcony(Transform seats, float x)
        {
            kit.Spot(seats, new Vector3(x, 3.2f, 15.2f));
            Platform(new Vector3(x, 3.12f, 15.2f), 3, 1.6f, "#7A84B8");
        }

        private void Saucer(Transform seats, Vector3 position)
        {
            kit.Spot(seats, position);
            Platform(position + Vector3.down * 0.1f, 3, 2.6f, "#9BE8C0");
        }

        private void Platform(Vector3 position, int stage, float width, string color)
        {
            GameObject disc = kit.Shape(PrimitiveType.Cylinder, null, "Floating disc", position, new Vector3(width, 0.08f, width), $"Disc {color.Substring(1)}", color);
            kit.Show(disc, from: stage, minSpots: kit.Spots.Count);
        }

        /// <summary>Something to look at for every shop upgrade.</summary>
        private void BuildShopProps()
        {
            Prop("billboard", 1, 1, new Vector3(-4, 2.4f, 10.85f), new Vector3(3.5f, 1.4f, 0.1f), "#FF7F50");
            Prop("bus-park", 1, 1, new Vector3(5, 1.2f, 14.5f), new Vector3(6, 2.4f, 2), "#F5C518");
            Transform band = kit.Show(new GameObject("Live music"), from: 1, upgrade: "live-music").transform;
            kit.Shape(PrimitiveType.Cube, band, "Podium", new Vector3(6.1f, 0.1f, 2.8f), new Vector3(1.6f, 0.2f, 1.4f), "Podium", "#7A3B69");
            for (int i = 0; i < 3; i++)
                kit.Shape(PrimitiveType.Capsule, band, "Musician", new Vector3(5.6f + i * 0.5f, 0.75f, 2.8f), new Vector3(0.35f, 0.55f, 0.35f), $"Musician {i}", new[] { "#E05A5A", "#5AE0A0", "#5A8FE0" }[i]);

            Prop("livestream", 2, SceneKit.LastStage, new Vector3(9.5f, 3.2f, 3.5f), new Vector3(0.15f, 2, 3.4f), "#FF3C7E");
            Prop("giant-door", 2, 2, new Vector3(0, 5.6f, 18.3f), new Vector3(5, 0.6f, 0.4f), "#F2C230");
            Transform helicopter = kit.Show(new GameObject("Helicopter"), from: 2, upgrade: "helicopter").transform;
            kit.Shape(PrimitiveType.Capsule, helicopter, "Body", new Vector3(8, 8.5f, 14), new Vector3(1.6f, 1.6f, 1.6f), "Helicopter", "#4E6E58").transform.rotation = Quaternion.Euler(90, 0, 0);
            kit.Shape(PrimitiveType.Cube, helicopter, "Rotor", new Vector3(8, 9.5f, 14), new Vector3(6, 0.06f, 0.3f), "Iron", "#33363B");

            Transform portal = kit.Show(new GameObject("Portal"), from: 3, upgrade: "portal").transform;
            for (int i = 0; i < 16; i++)
            {
                Vector3 offset = Quaternion.Euler(0, 0, i * 22.5f) * Vector3.up * 3.6f;
                kit.Shape(PrimitiveType.Sphere, portal, "Light", new Vector3(0, 3.4f, 34.5f) + offset, Vector3.one * 0.9f, "Portal", "#A05CFF");
            }
            Transform moon = kit.Show(new GameObject("Moon"), from: 3, upgrade: "moon-sign").transform;
            kit.Shape(PrimitiveType.Sphere, moon, "Moon", new Vector3(45, 38, 90), Vector3.one * 26, "Moon", "#E8E8EE");
            kit.Shape(PrimitiveType.Cylinder, moon, "Burger sign", new Vector3(41, 36, 76), new Vector3(8, 1.6f, 8), "SignBoard", "#F2C230");
            Transform clock = kit.Show(new GameObject("Time machine"), from: 3, upgrade: "time-guests").transform;
            kit.Shape(PrimitiveType.Cylinder, clock, "Dial", new Vector3(13, 4, 14), new Vector3(3, 0.1f, 3), "Board", "#E8CFA0").transform.rotation = Quaternion.Euler(90, -35, 0);
            Prop("ufo-pad", 3, 3, new Vector3(0, 7.5f, 30), new Vector3(5, 0.7f, 5), "#8FE0B0");
        }

        private void Prop(string upgradeId, int from, int to, Vector3 position, Vector3 size, string color) =>
            kit.Show(kit.Shape(PrimitiveType.Cube, null, $"Prop {upgradeId}", position, size, $"Prop {upgradeId}", color), from, to, upgrade: upgradeId);

        private void Hall(Transform room, float halfWidth, float front, float height, string wall, string floor)
        {
            const float back = -2.45f;
            string wallName = $"Wall {room.name}";
            float depth = front - back;
            float middle = (front + back) / 2;
            kit.Box(room, "Floor", new Vector3(0, -0.06f, middle), new Vector3(halfWidth * 2, 0.1f, depth), $"Floor {room.name}", floor);
            kit.Box(room, "Back wall", new Vector3(0, height / 2, back - 0.05f), new Vector3(halfWidth * 2, height, 0.1f), wallName, wall);
            kit.Box(room, "Left wall", new Vector3(-halfWidth, height / 2, middle), new Vector3(0.1f, height, depth), wallName, wall);
            kit.Box(room, "Right wall", new Vector3(halfWidth, height / 2, middle), new Vector3(0.1f, height, depth), wallName, wall);
            const float doorHalfWidth = 1.5f;
            float panel = halfWidth - doorHalfWidth;
            foreach (int side in new[] { -1, 1 })
                kit.Box(room, "Front wall", new Vector3(side * (doorHalfWidth + panel / 2), height / 2, front), new Vector3(panel, height, 0.1f), wallName, wall);
            Bounds(room, halfWidth, front);
        }

        private static void Bounds(Transform parent, float halfWidth, float front)
        {
            float middle = (front - 2.5f) / 2;
            SceneKit.Barrier(parent, new Vector3(0, 2, front), new Vector3(halfWidth * 2, 4, 0.2f));
            SceneKit.Barrier(parent, new Vector3(-halfWidth, 2, middle), new Vector3(0.2f, 4, front + 3));
            SceneKit.Barrier(parent, new Vector3(halfWidth, 2, middle), new Vector3(0.2f, 4, front + 3));
        }

        private Transform Stage(string name, int from, int to) => kit.Show(new GameObject(name), from, to).transform;
    }
}
