namespace CookingJourney.Core
{
    public sealed class Letter
    {
        public string From { get; }
        public string Body { get; }

        public Letter(string from, string body)
        {
            From = from;
            Body = body;
        }
    }
}
