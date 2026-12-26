using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The food complex: a balcony, two more wings and robots that order in code.</summary>
    public sealed class ActThreeBuilder : ActBuilder
    {
        public override int Number => 3;
        protected override (string, string, float, string, string, string) Light => ("#9DB8EA", "#F6F4FF", 0.62f, "#A4A9BC", "#A2A6B8", "#8A8AA0");
        protected override Vector3 Door => new Vector3(0, 0, 21);
        protected override (Vector3, Vector3) TitleShot => (new Vector3(-3, 4.8f, 17), new Vector3(4, 1.6f, 1));

        protected override void BuildRoom(PartBuilder room)
        {
            room.Model("shop_3");
            Hall(room, halfWidth: 12, front: 18.5f, height: 7);
            SeatPlan.AddTables(room, Number, "table_complex");
            room.Prop("giant-door", "giant_door", new Vector3(0, 5.6f, 18.3f));

            Transform balcony = room.Prop("second-floor", "balcony", Vector3.zero);
            SceneKit.Solid(balcony, "Balcony", new Vector3(0, 3.1f, 15.6f), new Vector3(20, 0.2f, 3.4f));
            for (int i = 0; i < 5; i++) SceneKit.Solid(balcony, "Pillar", new Vector3(-9 + i * 4.5f, 1.5f, 14.2f), new Vector3(0.3f, 3, 0.3f));
        }

        protected override void BuildAdditions(PartBuilder wings)
        {
            wings.Model("far_wing");
            wings.Solid("Far bench", new Vector3(9.4f, 0.44f, PartBuilder.BackZ - 0.1f), new Vector3(4.9f, 0.88f, 0.9f));
            wings.ShowWith(wings.Fryer(new Vector3(7.5f, PartBuilder.BenchHeight, PartBuilder.BackZ)), recipe: "long-fries");
            wings.BenchCrate("long-fries", 8.2f, "long-fries");
            wings.BenchCrate("glow", 8.75f, "glow-burger");
            wings.BenchCrate("mystery", 9.3f, "mystery-burger");
            wings.Solid("Assembly counter", new Vector3(6.6f, 0.5f, 0.9f), new Vector3(3.2f, 1, 0.6f));
            for (int i = 0; i < 4; i++) wings.Board(new Vector3(5.45f + i * 0.75f, 1.015f, 0.82f));

            wings.Model("left_wing");
            wings.Solid("Left bench", new Vector3(-4.9f, 0.44f, PartBuilder.BackZ - 0.1f), new Vector3(3, 0.88f, 0.9f));
            wings.Griddle("Griddle 3", new Vector3(-4.9f, PartBuilder.BenchHeight, PartBuilder.BackZ), 6);

            BuildRobotChart(wings.Root);
            wings.Machine("conveyor", new Vector3(-7.6f, 0, 0.3f), new Vector3(1.4f, 1.1f, 0.8f), Vector3.forward * 360);
            wings.Machine("robot", new Vector3(-9.6f, 0, 0.3f), new Vector3(0.9f, 1.9f, 0.7f), Vector3.up * 540);
            wings.Prop("livestream", "livestream", new Vector3(9.5f, 3.2f, 3.5f));
            wings.SpinningProp("helicopter", "helicopter", new Vector3(5.5f, 6.2f, 25), 40, Vector3.up * 900);
        }

        private static void BuildRobotChart(Transform parent)
        {
            Transform chart = SceneKit.Point(parent, "Robot chart", Vector3.zero);
            SceneKit.Model("chart_frame", chart, new Vector3(-2.02f, 2.3f, -2.34f));
            Transform label = SceneKit.Point(chart, "Text", new Vector3(-2.02f, 2.3f, -2.315f));
            label.rotation = Quaternion.LookRotation(Vector3.back);
            var text = label.gameObject.AddComponent<TextMesh>();
            text.font = KitchenAssets.BoldFont;
            text.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.anchor = TextAnchor.MiddleCenter;
            text.characterSize = 0.016f;
            text.fontSize = 72;
            text.color = new Color(0.5f, 1, 0.7f);
            chart.gameObject.AddComponent<CodeBoard>().Set("text", text);
        }
    }
}
