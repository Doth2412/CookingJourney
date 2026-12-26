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

    public static class ActOneLetters
    {
        public static readonly Letter Welcome = new Letter("Ngân hàng Tin Cậy",
            "Chia buồn về ông nội của bạn.\n\nTheo di chúc, bạn được thừa kế một quầy burger, một cái chảo, " +
            "và khoản nợ $800.\n\nÔng cũng để lại công thức sốt gia truyền. Chúng tôi đang giữ nó giúp bạn. " +
            "Rất cẩn thận. Trong két.\n\nTrả hết nợ, chúng tôi sẽ trả lại mảnh giấy.");

        public static readonly Letter PaidOff = new Letter("Ngân hàng Tin Cậy",
            "Chúng tôi xác nhận bạn đã trả hết nợ.\n\nKèm theo là mảnh công thức số 1. Chúng tôi đã nếm thử. " +
            "Hai nhân viên đã nghỉ việc để đi theo mùi hương.\n\nLưu ý: khoản vay gốc của ông nội bạn đã được bán lại " +
            "cho một tập đoàn. Họ sẽ sớm liên lạc.\n\n(Hết chặng 1. Bạn vẫn có thể nấu tiếp.)");
    }
}
