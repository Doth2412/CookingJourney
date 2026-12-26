using System;

namespace CookingJourney.Core
{
    public sealed class Wallet
    {
        public double Balance { get; private set; }
        public event Action Changed;

        public Wallet(double balance) => Balance = balance;

        public bool CanAfford(double amount) => Balance >= amount;

        public void Earn(double amount)
        {
            RequireNotNegative(amount);
            Balance += amount;
            Changed?.Invoke();
        }

        public bool TrySpend(double amount)
        {
            RequireNotNegative(amount);
            if (!CanAfford(amount)) return false;
            Balance -= amount;
            Changed?.Invoke();
            return true;
        }

        private static void RequireNotNegative(double amount)
        {
            if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount));
        }
    }
}
