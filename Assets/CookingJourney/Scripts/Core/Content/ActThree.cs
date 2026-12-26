using System;

namespace CookingJourney.Core
{
    /// <summary>The food complex. Verb: shoot.</summary>
    internal static class ActThree
    {
        private static readonly Action<RestaurantStats>[] Nothing = { };

        public static Act Create() => new Act
        {
            Title = "Tổ hợp ẩm thực",
            Creditor = "Chính phủ",
            Debt = 90e6,
            DailyBill = 25e3,
            BillName = "Thuế hạnh phúc",
            Tutorial = "Mua súng patty và vòi sốt ở nhánh Bếp. Phím 1–4 hoặc lăn chuột để đổi đồ nghề.",
            Opening = new Letter("Bộ An Ninh Lương Thực và Bất Thường",
                "Tập đoàn đã trả bạn mảnh công thức số 2: GIA VỊ KHÔNG NHÃN. Sau đó họ phá sản. Hai việc này không liên quan.\n\n" +
                "Chính phủ hiện giữ khoản nợ của bạn, nay là $90M. Chúng tôi đã xây thêm một tầng cho quán vì lý do an ninh.\n\n" +
                "Chúng tôi cũng cần hỏi vì sao khách của bạn lơ lửng vài giây sau khi ăn. Bạn không cần trả lời. " +
                "Chúng tôi chỉ muốn bạn biết là chúng tôi có hỏi."),
            Effects = new[] { Effects.Value(10), Effects.Demand(1.2), Effects.Spots(8), Effects.GriddleSlots(16), Effects.MenuSlots(4) },
            Ingredients = new[]
            {
                new Ingredient("glow", "Sốt phát sáng", 0.5),
                new Ingredient("long-fries", "Khoai 2 mét", 1, new CookingCurve(7, 9, 15, 22)),
                new Ingredient("mystery", "Nguyên liệu bí ẩn", 0.7)
            },
            Recipes = new[]
            {
                new Recipe("glow-burger", "Burger phát sáng", 1.8, "bun", "patty", "glow", "bun"),
                new Recipe("long-fries", "Khoai dài 2 mét", 1.3, "long-fries"),
                new Recipe("tower", "Tháp burger", 3, "bun", "patty", "cheese", "lettuce", "patty", "bacon", "tomato", "glow", "bun"),
                new Recipe("mystery-burger", "Burger không rõ", 2, "bun", "mystery", "patty", "bun"),
                new Recipe("talking", "Burger biết nói", 2.6, "bun", "patty", "mystery", "glow", "bun")
            },
            Upgrades = new UpgradeList(1.8)
                .Branch(UpgradeBranch.Menu, 900e3,
                    ("glow", "Sốt phát sáng", "Mở Burger phát sáng", new[] { Effects.Unlock("glow-burger") }),
                    ("long-fries", "Khoai dài 2 mét", "Mở Khoai dài 2 mét", new[] { Effects.Unlock("long-fries") }),
                    ("tower", "Tháp burger", "Mở Tháp burger, thêm ô menu thứ 5", new[] { Effects.Unlock("tower"), Effects.MenuSlots(5) }),
                    ("jet-shake", "Sữa lắc phản lực", "Mọi món đắt hơn", Nothing),
                    ("mystery", "Nguồn hàng bí ẩn", "Mở Burger không rõ", new[] { Effects.Unlock("mystery-burger") }),
                    ("talking", "Burger biết nói", "Nó xin đừng ăn nó. Khách rất thích", new[] { Effects.Unlock("talking") }))
                .Branch(UpgradeBranch.Kitchen, 750e3,
                    ("patty-gun", "Súng patty", "BẮN thịt lên vỉ từ xa. Chuột phải bắn xẻng để lật", new[] { Effects.Tool(ToolKind.PattyGun) }),
                    ("conveyor", "Băng chuyền", "Tự làm mọi món trong menu", new[]
                    {
                        Effects.Machine(new MachineSpec("conveyor", "Băng chuyền", 7))
                    }),
                    ("sauce-hose", "Vòi sốt cứu hỏa", "Phun sốt, nêm cả dãy món đang bay", new[] { Effects.Tool(ToolKind.SauceHose) }),
                    ("robot", "Robot xếp burger", "Tự làm mọi món. Đặt thịt lên thớt là thành burger khách cần", new[]
                    {
                        Effects.Machine(new MachineSpec("robot", "Robot xếp burger", 7)), Effects.AssemblesBurgers()
                    }))
                .Branch(UpgradeBranch.Shop, 750e3,
                    ("second-floor", "Mở tầng 2", "Thêm 6 chỗ và 20% khách", new[] { Effects.Spots(6) }),
                    ("livestream", "Livestream", "Thêm 20% khách", Nothing),
                    ("giant-door", "Cửa khổng lồ", "Thêm 20% khách, chờ lâu hơn 20%", new[] { Effects.Patience(1.2f) }),
                    ("helicopter", "Trực thăng thả khách", "Thêm 20% khách", Nothing))
                .ToArray(),
            Customers = new[]
            {
                new CustomerProfile("celebrity", "Người nổi tiếng", 80, 0.1, spawnWeight: 0.4, priceFactor: 4, fans: 4),
                new CustomerProfile("robot", "Robot", 70, 0.2, spawnWeight: 1, priceFactor: 1.5, ordersByCode: true)
            },
            RegularLines = new[]
            {
                "Quán có thang máy chưa con? Đầu gối ông yếu.",
                "Năm đồng. Thối lại thì thôi.",
                "Hồi đó có mấy người mặc đồ bạc tới tìm ông nội con. Cao lắm.",
                "Cái burger nó vừa chào ông. Lễ phép."
            }
        };
    }
}
