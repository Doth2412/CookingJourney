using UnityEngine;

namespace CookingJourney.Editor
{
    /// <summary>The space station: flying seats, and food that breaks the laws of nature.</summary>
    public sealed class ActFourBuilder : ActBuilder
    {
        public override int Number => 4;
        protected override (string, string, float, string, string, string) Light => ("#0D0B24", "#EAE4FF", 0.9f, "#B4ACDA", "#A9A2CC", "#8078B0");
        protected override Vector3 Door => new Vector3(0, 0, 40);
        protected override (Vector3, Vector3) TitleShot => (new Vector3(-3.5f, 5.5f, 20), new Vector3(5, 2.6f, 1));

        protected override void BuildRoom(PartBuilder room)
        {
            room.Model("shop_4");
            room.Solid("Deck", new Vector3(0, -0.06f, 16.75f), new Vector3(36, 0.1f, 38.5f));
            room.Solid("Back wall", new Vector3(0, 1.5f, -2.5f), new Vector3(36, 3, 0.1f));
            Bounds(room, 17.5f, 35);
            SeatPlan.AddTables(room, Number, "table_space");
            SeatPlan.AddDiscs(room);

            room.Prop("moon-sign", "moon", new Vector3(45, 38, 90), 27);
            room.Prop("ufo-pad", "ufo", new Vector3(0, 9.5f, 30));
            room.SpinningProp("portal", "portal", new Vector3(0, 3.4f, 34.5f), 0, Vector3.forward * 60);
            room.SpinningProp("time-guests", "clock", new Vector3(13, 4, 14), 223, Vector3.forward * -140);
        }

        protected override void BuildAdditions(PartBuilder lab)
        {
            lab.BenchCrate("cosmic-fries", 9.85f, "cosmic-fries");
            lab.BenchCrate("antigrav", 10.4f, "zero-g");
            lab.BenchCrate("black-hole", 10.95f, "black-hole");
            lab.Machine("clone", new Vector3(-11.4f, 0, 0.3f), new Vector3(0.9f, 1.9f, 0.8f), Vector3.up * 720);
            lab.Machine("endless-line", new Vector3(-13.6f, 0, 0.3f), new Vector3(2.2f, 1.4f, 1), Vector3.up * 200);
        }
    }
}
