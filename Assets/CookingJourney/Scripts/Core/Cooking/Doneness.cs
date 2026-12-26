namespace CookingJourney.Core
{
    /// <summary>How far one side of a food has cooked.</summary>
    public enum Doneness { Raw, Okay, Perfect, Overdone, Burnt }

    /// <summary>What a customer thinks of the food. Ordered from worst to best.</summary>
    public enum FoodGrade { Rejected, Overdone, Okay, Perfect }

    public static class DonenessExtensions
    {
        public static FoodGrade ToGrade(this Doneness doneness)
        {
            switch (doneness)
            {
                case Doneness.Okay: return FoodGrade.Okay;
                case Doneness.Perfect: return FoodGrade.Perfect;
                case Doneness.Overdone: return FoodGrade.Overdone;
                default: return FoodGrade.Rejected;
            }
        }
    }
}
