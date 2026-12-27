namespace CookingJourney.Core
{
    /// <summary>Everything that happened to the money in one day.</summary>
    public sealed class DayLedger
    {
        private double starSum;

        public double Revenue { get; private set; }
        public double Tips { get; private set; }
        public double Ingredients { get; private set; }
        public double Bill { get; private set; }
        public int Served { get; private set; }
        public int Perfect { get; private set; }
        public int Lost { get; private set; }

        /// <summary>People who left because of the prices.</summary>
        public int PutOff { get; private set; }
        public int Reviews { get; private set; }
        public double AverageStars => Reviews == 0 ? 0 : starSum / Reviews;
        public double Profit => Revenue + Tips - Ingredients - Bill;

        public void RecordSale(Sale sale, FoodGrade grade)
        {
            Revenue += sale.Price;
            Tips += sale.Tip;
            Served++;
            if (grade == FoodGrade.Perfect) Perfect++;
        }

        public void RecordIngredients(double cost) => Ingredients += cost;
        public void RecordBill(double cost) => Bill += cost;
        public void RecordLostCustomer() => Lost++;
        public void RecordPutOffCustomer() => PutOff++;

        public void RecordReview(double stars)
        {
            starSum += stars;
            Reviews++;
        }
    }
}
