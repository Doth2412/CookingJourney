using System;

namespace CookingJourney.Core
{
    /// <summary>The burger counter. Verb: flip.</summary>
    internal static class ActOne
    {
        private static readonly Action<RestaurantStats>[] Nothing = { };

        public static Act Create() => new Act
        {
            Title = "Quầy burger",
            Creditor = "Ngân hàng Tin Cậy",
            Debt = 800,
            DailyBill = 5,
            BillName = "Tiền điện",
            Tutorial = "Đặt thịt lên chảo. Nghe tiếng ting thì lật, ting lần nữa thì lấy lên.",
            Opening = new Letter("Ngân hàng Tin Cậy",
                "Chia buồn về ông nội của bạn.\n\nTheo di chúc, bạn được thừa kế một quầy burger, một cái chảo, " +
                "và khoản nợ $800.\n\nÔng cũng để lại công thức sốt gia truyền. Chúng tôi đang giữ nó giúp bạn. " +
                "Rất cẩn thận. Trong két.\n\nTrả hết nợ, chúng tôi sẽ trả lại mảnh giấy."),
            Ingredients = new[]
            {
                new Ingredient("bun", "Bánh mì", 0.15),
                new Ingredient("patty", "Thịt", 0.95, new CookingCurve(5, 7, 10, 14), sides: 2),
                new Ingredient("cheese", "Phô mai", 0.25),
                new Ingredient("lettuce", "Xà lách", 0.2),
                new Ingredient("tomato", "Cà chua", 0.2),
                new Ingredient("fries", "Khoai tây", 0.8, new CookingCurve(9, 12, 16, 22)),
                new Ingredient("soda", "Nước ngọt", 0.5, new CookingCurve(1.4f, 2f, 2.8f, 3.6f))
            },
            Recipes = new[]
            {
                new Recipe("classic", "Burger cổ điển", 1, "bun", "patty", "bun"),
                new Recipe("cheeseburger", "Burger phô mai", 1.2, "bun", "patty", "cheese", "bun"),
                new Recipe("garden", "Burger rau", 1.4, "bun", "lettuce", "patty", "tomato", "bun"),
                new Recipe("fries", "Khoai chiên", 0.7, "fries"),
                new Recipe("soda", "Nước ngọt", 0.5, "soda")
            },
            Upgrades = new UpgradeList(1.7)
                .Branch(UpgradeBranch.Menu, 20,
                    ("cheese", "Phô mai", "Mở Burger phô mai", new[] { Effects.Unlock("cheeseburger") }),
                    ("garden", "Vườn rau", "Mở Burger rau", new[] { Effects.Unlock("garden") }),
                    ("fryer", "Bếp chiên", "Mở Khoai chiên", new[] { Effects.Unlock("fries") }),
                    ("fresh-meat", "Thịt tươi", "Mọi món đắt hơn", Nothing),
                    ("soda", "Máy nước ngọt", "Mở Nước ngọt, thêm ô menu thứ 3", new[] { Effects.Unlock("soda"), Effects.MenuSlots(3) }),
                    ("toasted-bun", "Bánh tự nướng", "Mọi món đắt hơn", Nothing))
                .Branch(UpgradeBranch.Kitchen, 15,
                    ("griddle-3", "Chảo 3 chỗ", "Nướng 3 miếng cùng lúc", new[] { Effects.GriddleSlots(3) }),
                    ("shoes", "Giày chống trượt", "Đi nhanh hơn 30%", new[] { Effects.WalkSpeed(1.3f) }),
                    ("griddle-6", "Vỉ 6 chỗ", "Nướng 6 miếng cùng lúc", new[] { Effects.GriddleSlots(6) }),
                    ("wide-spatula", "Xẻng rộng", "Lật 2 miếng cạnh nhau", new[] { Effects.FlipWidth(2) }))
                .Branch(UpgradeBranch.Shop, 15,
                    ("sign", "Sơn lại biển hiệu", "Thêm 20% khách", Nothing),
                    ("neon", "Đèn neon", "Thêm 20% khách", Nothing),
                    ("flyers", "Tờ rơi", "Thêm 20% khách", Nothing),
                    ("chairs", "Ghế chờ", "Thêm 20% khách, chờ lâu hơn 20%", new[] { Effects.Patience(1.2f) }))
                .ToArray(),
            Customers = new[]
            {
                new CustomerProfile("neighbour", "Hàng xóm", 60, 0.1, spawnWeight: 4),
                new CustomerProfile("hurried", "Người vội", 35, 0.3, spawnWeight: 1),
                new CustomerProfile("mr-bay", "Ông Bảy", 90, 0, spawnWeight: 0, fixedRecipeId: "classic", fixedPrice: 5)
            },
            RegularLines = new[]
            {
                "Giống ông nội con làm ghê. Hơi cháy.",
                "Năm đồng. Như mọi khi.",
                "Ông nội con hay nhìn lên trời lắm. Chắc ngắm sao.",
                "Cái chảo đó ổng mang từ đâu về, không ai biết."
            }
        };
    }
}
