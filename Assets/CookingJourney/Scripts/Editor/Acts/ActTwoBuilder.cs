using CookingJourney.Game;
using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The restaurant: tables, a second griddle and the first machines.</summary>
    public sealed class ActTwoBuilder : ActBuilder
    {
        public override int Number => 2;
        protected override (string, string, float, string, string, string) Light => ("#A9DDF2", "#FFE9C8", 0.95f, "#C8C4C6", "#C2B4A8", "#A88C80");
        protected override Vector3 Door => new Vector3(0, 0, 13);
        protected override (Vector3, Vector3) TitleShot => (new Vector3(-1.5f, 2.6f, 10.5f), new Vector3(2.4f, 1.3f, 1));

        protected override void BuildRoom(PartBuilder room)
        {
            room.Model("shop_2");
            Hall(room, halfWidth: 7, front: 11, height: 3.6f);
            SeatPlan.AddTables(room, Number, "table_diner");
            room.Prop("billboard", "billboard", new Vector3(-4, 2.75f, 10.8f));
            room.Prop("bus-park", "bus", new Vector3(5, 0, 14.5f));
        }

        /// <summary>To the right of the first kitchen: a second griddle, and shelves for everything new.</summary>
        protected override void BuildAdditions(PartBuilder wing)
        {
            wing.Model("wing");
            wing.Solid("Bench", new Vector3(5, 0.44f, PartBuilder.BackZ - 0.1f), new Vector3(3.9f, 0.88f, 0.9f));
            wing.Griddle("Griddle 2", new Vector3(3.8f, PartBuilder.BenchHeight, PartBuilder.BackZ), 3);
            wing.BenchCrate("patty", 4.75f, null);
            wing.BenchCrate("sausage", 5.3f, "hot-dog");
            wing.BenchCrate("bacon", 5.85f, "bacon-burger");
            wing.BenchCrate("shake", 6.4f, "shake");

            wing.Machine("auto-fryer", new Vector3(-4, 0, 0.3f), new Vector3(0.8f, 1.3f, 0.7f), Vector3.up * 300);
            wing.Machine("helper", new Vector3(-5.6f, 0, 0.3f), new Vector3(0.7f, 1.5f, 0.6f), Vector3.up * 900);

            Transform band = wing.Prop("live-music", "band", new Vector3(6.1f, 0, 2.8f), -60);
            for (int i = 0; i < 3; i++)
                band.Find($"Player{i + 1}").gameObject.AddComponent<Bouncer>().Set("phase", property => property.floatValue = i * 0.9f);
        }
    }
}
