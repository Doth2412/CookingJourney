using System;

namespace CookingJourney.Core
{
    /// <summary>What the player owes the creditor of the current act.</summary>
    public sealed class Debt
    {
        private readonly Wallet wallet;

        public double Remaining { get; private set; }
        public bool IsPaid => Remaining <= 0;
        public event Action Changed;
        public event Action PaidOff;

        public Debt(Wallet wallet, double remaining)
        {
            this.wallet = wallet;
            Remaining = remaining;
        }

        /// <summary>Pays as much as the wallet allows and returns the amount.</summary>
        public double Pay()
        {
            double amount = Math.Min(wallet.Balance, Remaining);
            if (amount <= 0 || !wallet.TrySpend(amount)) return 0;
            Reduce(amount);
            return amount;
        }

        /// <summary>Takes a mandatory cost. What the wallet cannot cover becomes debt, so the game never ends.</summary>
        public void Charge(double amount)
        {
            double paid = Math.Min(wallet.Balance, amount);
            wallet.TrySpend(paid);
            if (amount <= paid || IsPaid) return;
            Remaining += amount - paid;
            Changed?.Invoke();
        }

        /// <summary>A new creditor bought the next loan.</summary>
        public void StartNew(double amount)
        {
            Remaining = amount;
            Changed?.Invoke();
        }

        public void Forgive(double amount) => Reduce(Math.Min(amount, Remaining));

        private void Reduce(double amount)
        {
            if (IsPaid) return;
            Remaining = Math.Max(0, Remaining - amount);
            Changed?.Invoke();
            if (IsPaid) PaidOff?.Invoke();
        }
    }
}
