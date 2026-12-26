using System;

namespace CookingJourney.Core
{
    /// <summary>One machine during a shift. Now and then it jams until someone gives it a knock.</summary>
    public sealed class Machine
    {
        private const float MinSecondsToJam = 45;
        private const float MaxSecondsToJam = 100;
        private const float SelfRepairSeconds = 25;

        private readonly Random random;
        private float secondsToJam;
        private float jamSecondsLeft;
        private float workLeft;

        public Machine(MachineSpec spec, Random random)
        {
            Spec = spec;
            this.random = random;
            ScheduleJam();
        }

        public MachineSpec Spec { get; }
        public CustomerOrder Order { get; private set; }
        public bool IsIdle => Order == null;
        public bool IsJammed => jamSecondsLeft > 0;

        public void Start(CustomerOrder order)
        {
            Order = order;
            workLeft = Spec.SecondsPerDish;
        }

        /// <summary>Returns true when the current dish is finished.</summary>
        public bool Work(float deltaSeconds, float speed)
        {
            if (IsJammed)
            {
                jamSecondsLeft -= deltaSeconds;
                if (!IsJammed) ScheduleJam();
                return false;
            }
            if (IsIdle) return false;

            secondsToJam -= deltaSeconds;
            if (secondsToJam <= 0)
            {
                jamSecondsLeft = SelfRepairSeconds;
                return false;
            }
            workLeft -= deltaSeconds * speed;
            return workLeft <= 0;
        }

        public CustomerOrder Finish()
        {
            CustomerOrder order = Order;
            Order = null;
            return order;
        }

        public void Knock()
        {
            jamSecondsLeft = 0;
            ScheduleJam();
        }

        private void ScheduleJam() =>
            secondsToJam = MinSecondsToJam + (float)random.NextDouble() * (MaxSecondsToJam - MinSecondsToJam);
    }
}
