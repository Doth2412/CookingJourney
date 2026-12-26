using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Runs every machine during a shift: they pick orders, cook them and send them off.</summary>
    public sealed class AutoKitchen
    {
        private const float DeliverySeconds = 8;

        private readonly ServiceShift shift;
        private readonly Action<Recipe> useIngredients;
        private readonly float speed;
        private readonly float outageStart;
        private readonly float outageEnd;
        private readonly List<Delivery> deliveries = new List<Delivery>();

        public AutoKitchen(ServiceShift shift, RestaurantStats stats, float outageSeconds, float shiftSeconds,
            Action<Recipe> useIngredients, Random random)
        {
            this.shift = shift;
            this.useIngredients = useIngredients;
            speed = stats.MachineSpeed;
            outageStart = (shiftSeconds - outageSeconds) / 2;
            outageEnd = outageStart + outageSeconds;
            Machines = stats.Machines.Select(spec => new Machine(spec, random)).ToArray();
            shift.OrderServed += (order, sale, grade) => Drop(order);
            shift.CustomerLeft += Drop;
        }

        public IReadOnlyList<Machine> Machines { get; }
        public IReadOnlyList<Delivery> Deliveries => deliveries;
        public bool HasPower => shift.ElapsedSeconds < outageStart || shift.ElapsedSeconds >= outageEnd;

        public event Action<Delivery> Dispatched;

        /// <summary>Raised when a dish arrived, or is no longer needed.</summary>
        public event Action<Delivery> Ended;

        public void Tick(float deltaSeconds)
        {
            if (HasPower)
                foreach (Machine machine in Machines) Run(machine, deltaSeconds);

            foreach (Delivery delivery in deliveries.ToArray())
            {
                delivery.Advance(deltaSeconds);
                if (delivery.Progress >= 1) shift.TryServe(delivery.Order, delivery.Dish);
            }
        }

        private void Run(Machine machine, float deltaSeconds)
        {
            if (machine.IsIdle && !machine.IsJammed && FindOrderFor(machine) is CustomerOrder order)
            {
                order.IsClaimedByMachine = true;
                useIngredients(order.Recipe);
                machine.Start(order);
            }
            if (!machine.Work(deltaSeconds, speed)) return;

            CustomerOrder finished = machine.Finish();
            var delivery = new Delivery(machine.Spec.Id, finished, Dish.Of(finished.Recipe.IngredientIds, FoodGrade.Okay), DeliverySeconds);
            deliveries.Add(delivery);
            Dispatched?.Invoke(delivery);
        }

        /// <summary>Machines leave fussy customers and blocked ones to the player.</summary>
        private CustomerOrder FindOrderFor(Machine machine) => shift.Orders
            .Where(order => !order.IsClaimedByMachine && !order.IsBlocked && !order.Customer.OnlyPerfect && machine.Spec.CanMake(order.Recipe))
            .OrderBy(order => order.PatienceLeft)
            .FirstOrDefault();

        private void Drop(CustomerOrder order)
        {
            foreach (Machine machine in Machines.Where(machine => machine.Order == order)) machine.Finish();
            foreach (Delivery delivery in deliveries.Where(delivery => delivery.Order == order).ToArray())
            {
                deliveries.Remove(delivery);
                Ended?.Invoke(delivery);
            }
        }
    }
}
