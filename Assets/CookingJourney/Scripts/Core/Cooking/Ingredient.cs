namespace CookingJourney.Core
{
    /// <summary>Something the pantry stocks. Cooked ingredients also have a curve.</summary>
    public sealed class Ingredient
    {
        public string Id { get; }
        public string Name { get; }
        public double BaseCost { get; }
        public CookingCurve Curve { get; }
        public int Sides { get; }

        public Ingredient(string id, string name, double baseCost, CookingCurve curve = null, int sides = 1)
        {
            Id = id;
            Name = name;
            BaseCost = baseCost;
            Curve = curve;
            Sides = sides;
        }

        public bool NeedsCooking => Curve != null;

        public CookingProcess StartCooking() => NeedsCooking ? new CookingProcess(Curve, Sides) : null;
    }
}
