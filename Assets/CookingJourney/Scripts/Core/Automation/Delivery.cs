using System;

namespace CookingJourney.Core
{
    /// <summary>A dish made by a machine on its way to the customer. The player can season it before it arrives.</summary>
    public sealed class Delivery
    {
        private readonly float travelSeconds;
        private float elapsed;

        public Delivery(string machineId, CustomerOrder order, Dish dish, float travelSeconds)
        {
            MachineId = machineId;
            Order = order;
            Dish = dish;
            this.travelSeconds = travelSeconds;
        }

        public string MachineId { get; }
        public CustomerOrder Order { get; }
        public Dish Dish { get; private set; }
        public float Progress => Math.Min(1, elapsed / travelSeconds);

        public void Advance(float deltaSeconds) => elapsed += deltaSeconds;
        public void Season() => Dish = Dish.Season();
    }
}
