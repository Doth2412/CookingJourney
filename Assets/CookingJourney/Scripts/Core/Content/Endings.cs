namespace CookingJourney.Core
{
    /// <summary>The letters around the choice at the end of the game.</summary>
    public static class Endings
    {
        public static readonly Letter Truth = new Letter("Hợp đồng gốc, có chữ ký của ông nội",
            "Đây là mảnh công thức cuối cùng. Ghép bốn mảnh lại, mặt sau là một bản hợp đồng.\n\n" +
            "Ông nội bạn chưa từng vay tiền. Ông mượn CÔNG THỨC từ chúng tôi, để nấu một bữa cho người bạn đang buồn. " +
            "Ngân hàng, tập đoàn, chính phủ: họ chỉ mua lại tờ giấy, hy vọng chiếm được nó.\n\n" +
            "Người làm chứng: một ông tên Bảy. Phí mượn: $5 một burger, trả mỗi ngày.\n\n" +
            "Bạn đã trả xong món nợ. Còn công thức, bạn muốn làm gì với nó?");

        public static readonly Letter Kept = new Letter("Liên minh Thiên hà",
            "Bạn giữ công thức. Chúng tôi tôn trọng điều đó. Chúng tôi cũng hơi sợ.\n\n" +
            "Từ giờ, mọi thực thể trong vũ trụ sẽ xếp hàng để cho bạn vay. Nợ sẽ tăng mãi. Burger cũng vậy.\n\n" +
            "Khi nào mệt, bạn vẫn có thể trả công thức lại ở máy tính.");

        public static readonly Letter Returned = new Letter("Không có người gửi",
            "Sáng nay bạn thức dậy trong quầy burger cũ. Một cái chảo. Hai chỗ nướng. Bức tường còn nguyên.\n\n" +
            "Không còn nợ. Không còn thư đòi nợ. Ngoài cửa có tiếng gậy gõ lộc cộc quen thuộc.\n\n" +
            "Chỉ còn một vị khách.");

        public static readonly Letter LastWords = new Letter("Ông Bảy",
            "Bữa đó vợ ông mới mất. Ông ngồi trước quầy này, không nói gì. Ông nội con nấu cho ông một cái burger, " +
            "ngon tới mức ông khóc luôn.\n\nÔng hỏi bao nhiêu. Ổng nói: năm đồng. Mai ghé nữa nha.\n\n" +
            "Vậy là ngày nào ông cũng ghé. Để ổng khỏi phải ăn một mình, chứ ông đâu có đói.\n\n" +
            "Cái burger con vừa làm không có sốt gì hết. Mà ngon y vậy.\n\nNăm đồng nè. Mai ông ghé nữa nha.");

        public static Letter EndlessCreditor(string name, string debt) => new Letter(name,
            $"Chúc mừng, bạn đã trả xong người trước.\n\nBây giờ tới lượt chúng tôi. Khoản nợ: {debt}.\n\n" +
            "Xin đừng hỏi chúng tôi cho vay từ lúc nào.");
    }
}
