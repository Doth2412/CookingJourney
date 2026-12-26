namespace CookingJourney.Core
{
    /// <summary>What the player achieved over the whole game. Shown in the credits.</summary>
    public sealed class Records
    {
        public int Served { get; private set; }
        public int Perfect { get; private set; }
        public double Earned { get; private set; }

        public Records(int served, int perfect, double earned)
        {
            Served = served;
            Perfect = perfect;
            Earned = earned;
        }

        public void Add(DayLedger day)
        {
            Served += day.Served;
            Perfect += day.Perfect;
            Earned += day.Revenue + day.Tips;
        }
    }
}
