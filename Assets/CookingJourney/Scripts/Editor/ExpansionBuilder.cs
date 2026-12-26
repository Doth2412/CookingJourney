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

        private void BuildRestaurant() => Hall(Stage("Restaurant", "shop_2", 1, 1), halfWidth: 7, front: 11, height: 3.6f);

        private void BuildComplex()
        {
            Hall(Stage("Complex", "shop_3", 2, 2), halfWidth: 12, front: 18.5f, height: 7);
            Transform floor = kit.Show(SceneKit.Model("balcony", null, Vector3.zero), from: 2, to: 2, upgrade: "second-floor").transform;
            floor.name = "Second floor";
            SceneKit.Solid(floor, "Balcony", new Vector3(0, 3.1f, 15.6f), new Vector3(20, 0.2f, 3.4f));
            for (int i = 0; i < 5; i++) SceneKit.Solid(floor, "Pillar", new Vector3(-9 + i * 4.5f, 1.5f, 14.2f), new Vector3(0.3f, 3, 0.3f));
            BuildRobotChart();
        }

        private void BuildRobotChart()
        {
            GameObject chart = kit.Show(new GameObject("Robot chart"), from: 2);
            SceneKit.Model("chart_frame", chart.transform, new Vector3(-2.02f, 2.3f, -2.34f));
            Transform label = SceneKit.Point(chart.transform, "Text", new Vector3(-2.02f, 2.3f, -2.315f));
            label.rotation = Quaternion.LookRotation(Vector3.back);
            var text = label.gameObject.AddComponent<TextMesh>();
            text.font = KitchenAssets.BoldFont;
            text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.anchor = TextAnchor.MiddleCenter;
            text.characterSize = 0.016f;
            text.fontSize = 72;
            text.color = new Color(0.5f, 1, 0.7f);
            CodeBoard = chart.AddComponent<CodeBoard>().Set("text", text);
        }

        private void BuildMegastructure()
        {
            Transform space = Stage("Megastructure", "shop_4", 3, 3);
            SceneKit.Solid(space, "Deck", new Vector3(0, -0.06f, 16.75f), new Vector3(36, 0.1f, 38.5f));
            SceneKit.Solid(space, "Back wall", new Vector3(0, 1.5f, -2.5f), new Vector3(36, 3, 0.1f));
            Bounds(space, 17.5f, 35);
        }

        /// <summary>To the right of the first kitchen: a second griddle, and shelves for everything new.</summary>
        private void BuildKitchenWing()
        {
            Transform wing = Stage("Kitchen wing", "wing", 1, SceneKit.LastStage);
            SceneKit.Solid(wing, "Bench", new Vector3(5, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(3.9f, 0.88f, 0.9f));
            kit.Griddle("Griddle 2", new Vector3(3.8f, SceneKit.BenchHeight, SceneKit.BackZ), 3);
            WingCrate("patty", 4.75f, 1, null);
            WingCrate("sausage", 5.3f, 1, "hot-dog");
            WingCrate("bacon", 5.85f, 1, "bacon-burger");
            WingCrate("shake", 6.4f, 1, "shake");

            Transform farWing = Stage("Far wing", "far_wing", 2, SceneKit.LastStage);
            SceneKit.Solid(farWing, "Bench", new Vector3(9.4f, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(4.9f, 0.88f, 0.9f));
            kit.Show(kit.Fryer(new Vector3(7.5f, SceneKit.BenchHeight, SceneKit.BackZ)), from: 2, recipe: "long-fries");
            WingCrate("long-fries", 8.2f, 2, "long-fries");
            WingCrate("glow", 8.75f, 2, "glow-burger");
            WingCrate("mystery", 9.3f, 2, "mystery-burger");
            WingCrate("cosmic-fries", 9.85f, 3, "cosmic-fries");
            WingCrate("antigrav", 10.4f, 3, "zero-g");
            WingCrate("black-hole", 10.95f, 3, "black-hole");

            SceneKit.Solid(farWing, "Assembly counter", new Vector3(6.6f, 0.5f, 0.9f), new Vector3(3.2f, 1, 0.6f));
            for (int i = 0; i < 4; i++) kit.Show(SceneKit.Board(new Vector3(5.45f + i * 0.75f, 1.015f, 0.82f)), from: 2);

            Transform leftWing = Stage("Left wing", "left_wing", 2, SceneKit.LastStage);
            SceneKit.Solid(leftWing, "Bench", new Vector3(-4.9f, 0.44f, SceneKit.BackZ - 0.1f), new Vector3(3, 0.88f, 0.9f));
            kit.Griddle("Griddle 3", new Vector3(-4.9f, SceneKit.BenchHeight, SceneKit.BackZ), 6);
        }

        private void WingCrate(string ingredientId, float x, int stage, string recipe) =>
            kit.Show(SceneKit.Crate(ingredientId, new Vector3(x, SceneKit.BenchHeight, SceneKit.BackZ)), from: stage, recipe: recipe);

        private void BuildMachines()
        {
            Vector3 upright = Vector3.up * 300;
            kit.Machine("auto-fryer", 1, new Vector3(-4, 0, 0.3f), new Vector3(0.8f, 1.3f, 0.7f), upright);
            kit.Machine("helper", 1, new Vector3(-5.6f, 0, 0.3f), new Vector3(0.7f, 1.5f, 0.6f), Vector3.up * 900);
            kit.Machine("conveyor", 2, new Vector3(-7.6f, 0, 0.3f), new Vector3(1.4f, 1.1f, 0.8f), Vector3.forward * 360);
            kit.Machine("robot", 2, new Vector3(-9.6f, 0, 0.3f), new Vector3(0.9f, 1.9f, 0.7f), Vector3.up * 540);
            kit.Machine("clone", 3, new Vector3(-11.4f, 0, 0.3f), new Vector3(0.9f, 1.9f, 0.8f), Vector3.up * 720);
            kit.Machine("endless-line", 3, new Vector3(-13.6f, 0, 0.3f), new Vector3(2.2f, 1.4f, 1), Vector3.up * 200);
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
            Platform(new Vector3(x, 3.16f, 15.2f), 1.6f);
        }

        private void Saucer(Transform seats, Vector3 position)
        {
            kit.Spot(seats, position);
            Platform(position + Vector3.down * 0.05f, 2.6f);
        }

        private void Platform(Vector3 position, float width)
        {
            GameObject disc = SceneKit.Model("disc", null, position);
            disc.transform.localScale = new Vector3(width, 1.4f, width);
            kit.Show(disc, from: SceneKit.LastStage, minSpots: kit.Spots.Count);
        }

        /// <summary>Something to look at for every shop upgrade.</summary>
        private void BuildShopProps()
        {
            const int last = SceneKit.LastStage;
            Prop("billboard", "billboard", 1, 1, new Vector3(-4, 2.75f, 10.8f));
            Prop("bus-park", "bus", 1, 1, new Vector3(5, 0, 14.5f));
            Transform band = Prop("live-music", "band", 1, last, new Vector3(6.1f, 0, 2.8f), -60);
            for (int i = 0; i < 3; i++)
                band.Find($"Player{i + 1}").gameObject.AddComponent<Bouncer>().Set("phase", property => property.floatValue = i * 0.9f);

            Prop("livestream", "livestream", 2, last, new Vector3(9.5f, 3.2f, 3.5f));
            Prop("giant-door", "giant_door", 2, 2, new Vector3(0, 5.6f, 18.3f));
            SpinningProp("helicopter", "helicopter", 2, new Vector3(5.5f, 6.2f, 25), 40, Vector3.up * 900);
            SpinningProp("portal", "portal", 3, new Vector3(0, 3.4f, 34.5f), 0, Vector3.forward * 60);
            Prop("moon-sign", "moon", 3, 3, new Vector3(45, 38, 90), 27);
            SpinningProp("time-guests", "clock", 3, new Vector3(13, 4, 14), 223, Vector3.forward * -140);
            Prop("ufo-pad", "ufo", 3, 3, new Vector3(0, 9.5f, 30));
        }

        private Transform Prop(string upgradeId, string model, int from, int to, Vector3 position, float yaw = 0)
        {
            GameObject prop = kit.Show(SceneKit.Model(model, null, position, yaw), from, to, upgrade: upgradeId);
            prop.name = $"Prop {upgradeId}";
            return prop.transform;
        }

        private void SpinningProp(string upgradeId, string model, int from, Vector3 position, float yaw, Vector3 spin) =>
            SceneKit.Spin(Prop(upgradeId, model, from, SceneKit.LastStage, position, yaw).Find("Spin"), spin);

        /// <summary>The colliders of a big room. Its model already has the walls.</summary>
        private static void Hall(Transform room, float halfWidth, float front, float height)
        {
            const float back = -2.45f;
            float depth = front - back;
            float middle = (front + back) / 2;
            SceneKit.Solid(room, "Floor", new Vector3(0, -0.06f, middle), new Vector3(halfWidth * 2, 0.1f, depth));
            SceneKit.Solid(room, "Back wall", new Vector3(0, height / 2, back - 0.05f), new Vector3(halfWidth * 2, height, 0.1f));
            SceneKit.Solid(room, "Left wall", new Vector3(-halfWidth, height / 2, middle), new Vector3(0.1f, height, depth));
            SceneKit.Solid(room, "Right wall", new Vector3(halfWidth, height / 2, middle), new Vector3(0.1f, height, depth));
            const float doorHalfWidth = 1.5f;
            float panel = halfWidth - doorHalfWidth;
            foreach (int side in new[] { -1, 1 })
                SceneKit.Solid(room, "Front wall", new Vector3(side * (doorHalfWidth + panel / 2), height / 2, front), new Vector3(panel, height, 0.1f));
            Bounds(room, halfWidth, front);
        }

        private static void Bounds(Transform parent, float halfWidth, float front)
        {
            float middle = (front - 2.5f) / 2;
            SceneKit.Barrier(parent, new Vector3(0, 2, front), new Vector3(halfWidth * 2, 4, 0.2f));
            SceneKit.Barrier(parent, new Vector3(-halfWidth, 2, middle), new Vector3(0.2f, 4, front + 3));
            SceneKit.Barrier(parent, new Vector3(halfWidth, 2, middle), new Vector3(0.2f, 4, front + 3));
        }

        private Transform Stage(string name, string model, int from, int to)
        {
            GameObject stage = kit.Show(SceneKit.Model(model, null, Vector3.zero), from, to);
            stage.name = name;
            return stage.transform;
        }
    }
}
