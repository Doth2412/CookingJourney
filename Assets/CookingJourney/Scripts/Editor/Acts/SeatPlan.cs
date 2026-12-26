using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CookingJourney.Editor
{
    public enum SeatKind { Counter, Table, Balcony, Saucer }

    /// <summary>
    /// Where customers wait, in the order the seats are filled. A seat stays for good, but its table looks different in each room,
    /// so both the additions and the rooms read this list.
    /// </summary>
    public static class SeatPlan
    {
        public readonly struct Seat
        {
            public readonly int Number;
            public readonly int Act;
            public readonly SeatKind Kind;
            public readonly Vector3 Position;

            public Seat(int number, int act, SeatKind kind, Vector3 position) => (Number, Act, Kind, Position) = (number, act, kind, position);
        }

        // Act, kind, count, position of the first seat, distance to the next.
        private static readonly (int act, SeatKind kind, int count, Vector3 first, float step)[] Rows =
        {
            (1, SeatKind.Counter, 4, new Vector3(-1.95f, 0, 1.75f), 1.15f),
            (2, SeatKind.Table, 6, new Vector3(-5, 0, 4.8f), 2),
            (2, SeatKind.Table, 4, new Vector3(-4.5f, 0, 7.8f), 3),
            (3, SeatKind.Table, 8, new Vector3(-9.1f, 0, 10.8f), 2.6f),
            (3, SeatKind.Balcony, 6, new Vector3(-7.5f, 3.2f, 15.2f), 3),
            (4, SeatKind.Table, 10, new Vector3(-13.5f, 0, 20), 3),
            (4, SeatKind.Saucer, 6, new Vector3(-12.5f, 4.5f, 26), 5)
        };

        public static IReadOnlyList<Seat> All { get; } = Rows
            .SelectMany(row => Enumerable.Range(0, row.count).Select(i => (row, position: row.first + Vector3.right * (i * row.step))))
            .Select((seat, index) => new Seat(index + 1, seat.row.act, seat.row.kind, seat.position))
            .ToArray();

        /// <summary>The seats that an act adds.</summary>
        public static void AddSpots(PartBuilder part, int act)
        {
            foreach (Seat seat in All.Where(seat => seat.Act == act)) part.Spot(seat.Number, seat.Position);
        }

        /// <summary>A table at every seat that has one by this act.</summary>
        public static void AddTables(PartBuilder part, int act, string model)
        {
            foreach (Seat seat in All.Where(seat => seat.Kind == SeatKind.Table && seat.Act <= act))
                Furnish(part, seat, part.Model(model, seat.Position + Vector3.back * 0.75f), "Table");
        }

        /// <summary>In space the seats without a floor get a flying disc.</summary>
        public static void AddDiscs(PartBuilder part)
        {
            foreach (Seat seat in All.Where(seat => seat.Kind == SeatKind.Balcony || seat.Kind == SeatKind.Saucer))
            {
                GameObject disc = part.Model("disc", seat.Position + Vector3.down * 0.05f);
                float width = seat.Kind == SeatKind.Balcony ? 1.6f : 2.6f;
                disc.transform.localScale = new Vector3(width, 1.4f, width);
                Furnish(part, seat, disc, "Disc");
            }
        }

        private static void Furnish(PartBuilder part, Seat seat, GameObject furniture, string kind)
        {
            furniture.name = $"{kind} {seat.Number}";
            part.ShowWith(furniture, minSpots: seat.Number);
        }
    }
}
