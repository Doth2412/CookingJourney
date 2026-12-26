using System;

namespace CookingJourney.Core
{
    /// <summary>The megastructure. Verb: pull with gravity.</summary>
    internal static class ActFour
    {
        private static readonly Action<RestaurantStats>[] Nothing = { };

        public static Act Create() => new Act
        {
            Title = "Siêu công trình",
            Creditor = "Liên minh Thiên hà",
            Debt = 15e9,
            DailyBill = 2.5e6,
            BillName = "Thuế trọng lực",
            Tutorial = "Mua găng trọng lực ở nhánh Bếp: giữ chuột trái để HÚT món, chuột phải để thả cho đúng khách.",
            Opening = new Letter("Liên minh Thiên hà, Phòng Thu Nợ",
                "CHÀO SINH VẬT NẤU ĂN.\n\nChính phủ của bạn đã trả mảnh công thức số 3: NGUYÊN LIỆU PHÁT SÁNG. " +
                "Họ cũng nhường luôn món nợ cho chúng tôi, rất nhanh, và khóc.\n\nKhoản nợ: $15B. Chúng tôi đã dời quán của bạn " +
                "ra chỗ rộng hơn. Bầu trời là tạm thời.\n\nChúng tôi biết ông nội của bạn. Chúng tôi biết ông ấy rất rõ."),
            Effects = new[]
            {
                Effects.Value(10), Effects.Demand(1.2), Effects.Spots(10), Effects.GriddleSlots(24), Effects.MenuSlots(5), Effects.MachineSpeed(1.3f)
            },
            Ingredients = new[]
            {
                new Ingredient("antigrav", "Phô mai phản trọng lực", 0.5),
                new Ingredient("cosmic-fries", "Khoai vũ trụ", 1, new CookingCurve(5, 7, 14, 22)),
                new Ingredient("black-hole", "Hố đen mini", 0.8)
            },
            Recipes = new[]
            {
                new Recipe("zero-g", "Burger không trọng lực", 2, "bun", "patty", "antigrav", "bun"),
                new Recipe("cosmic-fries", "Khoai chiên vũ trụ", 1.5, "cosmic-fries"),
                new Recipe("black-hole", "Burger hố đen", 2.4, "bun", "patty", "black-hole", "bun"),
                new Recipe("quantum", "Burger lượng tử", 2.8, "bun", "patty", "antigrav", "black-hole", "bun"),
                new Recipe("primal", "Burger nguyên thủy", 3.4, "bun", "patty", "glow", "mystery", "black-hole", "antigrav", "bun")
            },
            Upgrades = new UpgradeList(1.8)
                .Branch(UpgradeBranch.Menu, 140e6,
                    ("zero-g", "Phô mai phản trọng lực", "Mở Burger không trọng lực", new[] { Effects.Unlock("zero-g") }),
                    ("cosmic-fries", "Khoai vũ trụ", "Mở Khoai chiên vũ trụ", new[] { Effects.Unlock("cosmic-fries") }),
                    ("black-hole", "Hố đen mini", "Mở Burger hố đen, thêm ô menu thứ 6", new[] { Effects.Unlock("black-hole"), Effects.MenuSlots(6) }),
                    ("multiverse", "Combo đa vũ trụ", "Mọi món đắt hơn ở mọi vũ trụ", Nothing),
                    ("quantum", "Burger lượng tử", "Vừa ngon vừa chưa nấu", new[] { Effects.Unlock("quantum") }),
                    ("primal", "Burger nguyên thủy", "Món đầu tiên của vũ trụ", new[] { Effects.Unlock("primal") }))
                .Branch(UpgradeBranch.Kitchen, 110e6,
                    ("gravity-glove", "Găng trọng lực", "HÚT cả đống món rồi thả, món tự bay tới đúng khách", new[]
                    {
                        Effects.Tool(ToolKind.GravityGlove), Effects.HandSize(12)
                    }),
                    ("volcano", "Vỉ núi lửa", "Chín nhanh gấp đôi và không bao giờ cháy", new[] { Effects.CookSpeed(2), Effects.NeverBurns() }),
                    ("clone", "Nhân bản chính mình", "Bản sao tự làm mọi món", new[]
                    {
                        Effects.Machine(new MachineSpec("clone", "Bản sao của bạn", 4.5f))
                    }),
                    ("endless-line", "Dây chuyền vô tận", "Tự làm mọi món, rất nhanh", new[]
                    {
                        Effects.Machine(new MachineSpec("endless-line", "Dây chuyền vô tận", 3.5f))
                    }))
                .Branch(UpgradeBranch.Shop, 110e6,
                    ("ufo-pad", "Bãi đáp đĩa bay", "Thêm 6 chỗ và 20% khách", new[] { Effects.Spots(6) }),
                    ("portal", "Cổng không gian", "Thêm 20% khách", Nothing),
                    ("moon-sign", "Biển hiệu trên Mặt Trăng", "Thêm 20% khách, chờ lâu hơn 20%", new[] { Effects.Patience(1.2f) }),
                    ("time-guests", "Khách từ tương lai", "Thêm 20% khách", Nothing))
                .ToArray(),
            Customers = new[]
            {
                new CustomerProfile("alien", "Người ngoài hành tinh", 65, 0.2, spawnWeight: 2, priceFactor: 1.5, floats: true),
                new CustomerProfile("future-self", "Chính bạn từ tương lai", 60, 0.3, spawnWeight: 0.5, priceFactor: 2, acceptsAnything: true)
            },
            RegularLines = new[]
            {
                "Năm đồng. Ủa, mình đang ở đâu đây?",
                "Mấy ông mặc đồ bạc kia kìa. Vẫn cao.",
                "Ông nội con không vay tiền đâu. Ông biết mà. Ông có mặt bữa đó.",
                "Trả xong rồi thì con tính sao? Giữ, hay trả?"
            }
        };
    }
}
