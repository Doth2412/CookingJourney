using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The burger counter. Its additions are the first kitchen, which never moves.</summary>
    public sealed class ActOneBuilder : ActBuilder
    {
        private const float CounterHeight = 1f;
        private const float CounterZ = 0.9f;

        public override int Number => 1;
        protected override (string, string, float, string, string, string) Light => ("#8ED1F0", "#FFF0D6", 0.95f, "#C4C8D2", "#C2B6AC", "#A89286");
        protected override Vector3 Door => new Vector3(0, 0, 7);
        protected override (Vector3, Vector3) TitleShot => (new Vector3(-0.6f, 1.75f, 5.2f), new Vector3(1.1f, 1.25f, 0));

        protected override void BuildRoom(PartBuilder room)
        {
            room.Model("shop_1");
            room.Solid("Shop floor", new Vector3(0, -0.05f, 3.5f), new Vector3(6, 0.1f, 5f));
            room.Solid("Left wall", new Vector3(-3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f));
            room.Solid("Right wall", new Vector3(3.05f, 1.5f, 1.75f), new Vector3(0.1f, 3, 8.5f));
            room.Solid("Front wall left", new Vector3(-1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f));
            room.Solid("Front wall right", new Vector3(1.9f, 1.5f, 6.05f), new Vector3(2.4f, 3, 0.1f));

            room.Prop("sign", "shop_sign", new Vector3(0, 2.72f, 5.93f));
            room.Prop("neon", "neon", new Vector3(0, 2.28f, 5.85f));
            room.Prop("flyers", "flyers", new Vector3(-2.97f, 1.75f, 2.35f));
            room.Prop("chairs", "chairs", new Vector3(2.65f, 0, 4));
        }

        protected override void BuildAdditions(PartBuilder kitchen)
        {
            kitchen.Model("first_kitchen");
            kitchen.Solid("Kitchen floor", new Vector3(0, -0.05f, -0.7f), new Vector3(6, 0.1f, 3.4f));
            kitchen.Solid("Back wall", new Vector3(0, 1.5f, -2.44f), new Vector3(6, 3, 0.1f));
            kitchen.Solid("Counter", new Vector3(0, CounterHeight / 2, CounterZ), new Vector3(6, CounterHeight, 0.6f));
            kitchen.Solid("Back bench", new Vector3(0, 0.44f, PartBuilder.BackZ - 0.1f), new Vector3(5.9f, 0.88f, 0.9f));
            kitchen.Solid("Side shelf", new Vector3(-2.65f, 0.4f, -0.4f), new Vector3(0.6f, 0.8f, 1.9f));

            kitchen.Griddle("Griddle", new Vector3(-0.4f, PartBuilder.BenchHeight, PartBuilder.BackZ), 3);
            kitchen.ShowWith(kitchen.Fryer(new Vector3(0.95f, PartBuilder.BenchHeight, PartBuilder.BackZ)), recipe: "fries");
            BuildDrinkMachine(kitchen);
            BuildCrates(kitchen);
            foreach (float x in new[] { -1.2f, 0f }) kitchen.Board(new Vector3(x, CounterHeight + 0.015f, CounterZ - 0.08f));
            BuildSmallStations(kitchen);
        }

        private static void BuildDrinkMachine(PartBuilder kitchen)
        {
            var position = new Vector3(2.1f, PartBuilder.BenchHeight, PartBuilder.BackZ);
            Transform machine = SceneKit.Point(kitchen.Root, "Drink machine", position);
            SceneKit.Model("drink_machine", machine, position);
            SceneKit.Solid(machine, "Body", position + new Vector3(0, 0.38f, -0.16f), new Vector3(0.62f, 0.76f, 0.32f));
            CookingSlot slot = kitchen.Slot(machine, "Tap", new Vector3(0, 0.045f, 0.13f), new Vector3(0.45f, 0.4f, 0.3f), "Pour", true, "soda");
            machine.gameObject.AddComponent<CookingStation>().SetArray("slots", new[] { slot });
            kitchen.ShowWith(machine.gameObject, recipe: "soda");
        }

        private static void BuildCrates(PartBuilder kitchen)
        {
            const float towardsPlayer = 90;
            var shelf = new Vector3(-2.6f, 0.8f, 0);
            kitchen.Crate("patty", new Vector3(-1.45f, PartBuilder.BenchHeight, PartBuilder.BackZ));
            kitchen.Crate("bun", shelf + Vector3.forward * 0.3f, towardsPlayer);
            kitchen.ShowWith(kitchen.Crate("cheese", shelf + Vector3.back * 0.15f, towardsPlayer), recipe: "cheeseburger");
            kitchen.ShowWith(kitchen.Crate("lettuce", shelf + Vector3.back * 0.6f, towardsPlayer), recipe: "garden");
            kitchen.ShowWith(kitchen.Crate("tomato", shelf + Vector3.back * 1.05f, towardsPlayer), recipe: "garden");
            kitchen.BenchCrate("fries", 1.6f, "fries");
        }

        private static void BuildSmallStations(PartBuilder kitchen)
        {
            kitchen.Station("Trash bin", "trash_bin", new Vector3(2.7f, 0, -0.4f), Vector3.up * 0.35f, new Vector3(0.45f, 0.7f, 0.45f))
                .AddComponent<TrashBin>();
            kitchen.Station("Service bell", "bell", new Vector3(1.1f, CounterHeight + 0.05f, CounterZ - 0.1f), Vector3.zero, new Vector3(0.2f, 0.14f, 0.2f))
                .AddComponent<ServiceBell>();
            GameObject sign = kitchen.Station("Open sign", "open_sign", new Vector3(1.75f, CounterHeight + 0.2f, CounterZ - 0.1f),
                Vector3.zero, new Vector3(0.56f, 0.38f, 0.08f));
            sign.AddComponent<OpenSign>().Set("sign", sign.transform.GetChild(0).Find("Board"));
            kitchen.Station("Computer", "computer", new Vector3(2.6f, CounterHeight + 0.22f, CounterZ - 0.02f),
                Vector3.zero, new Vector3(0.52f, 0.44f, 0.42f)).AddComponent<ManagementComputer>();
        }
    }
}
