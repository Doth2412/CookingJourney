using System;

namespace CookingJourney.Core
{
    /// <summary>The restaurant. Verbs: throw and season. The first helpers arrive.</summary>
    internal static class ActTwo
    {
        private static readonly Action<RestaurantStats>[] Nothing = { };

        public static Act Create() => new Act
        {
            Title = "Nhà hàng",
            Creditor = "Tập đoàn Nuốt Trọn",
            Debt = 250e3,
            DailyBill = 300,
            BillName = "Phí thở trong khu trung tâm",
            Tutorial = "Chuột phải: NÉM món cho khách ở xa. Giữ E: NÊM sốt gia truyền, món thường thành hoàn hảo.",
            Opening = new Letter("Tập đoàn Nuốt Trọn",
                "Ngân hàng đã trả bạn mảnh công thức số 1: SỐT GIA TRUYỀN. Họ cũng đã bán món nợ gốc cho chúng tôi.\n\n" +
                "Khoản nợ mới: $250K. Để giúp bạn trả nhanh hơn, chúng tôi đã cho người đập bức tường bên cạnh. " +
                "Không cần cảm ơn. Hóa đơn đập tường đã tính vào nợ.\n\n" +
                "Tái bút: đã có người cắm trại trước quán bạn. Họ nói họ ngửi thấy tương lai."),
            Effects = new[]
            {
                Effects.Value(10), Effects.Demand(1.2), Effects.Spots(6), Effects.GriddleSlots(8),
                Effects.Throwing(), Effects.Seasoning()
            },
            Ingredients = new[]
            {
                new Ingredient("bacon", "Thịt xông khói", 0.35),
                new Ingredient("sausage", "Xúc xích", 0.7, new CookingCurve(5, 7, 22, 32)),
                new Ingredient("shake", "Sữa lắc", 0.6, new CookingCurve(0.5f, 1f, 1000, 2000), isShaken: true)
            },
            Recipes = new[]
            {
                new Recipe("bacon-burger", "Burger xông khói", 1.6, "bun", "patty", "bacon", "bun"),
                new Recipe("hot-dog", "Hot dog", 1, "bun", "sausage", "bun"),
                new Recipe("shake", "Sữa lắc", 0.9, "shake"),
                new Recipe("triple", "Burger ba tầng", 2.4, "bun", "patty", "cheese", "patty", "bacon", "patty", "bun")
            },
            Upgrades = new UpgradeList(1.75)
                .Branch(UpgradeBranch.Menu, 3500,
                    ("bacon", "Thịt xông khói", "Mở Burger xông khói", new[] { Effects.Unlock("bacon-burger") }),
                    ("hot-dog", "Máy hot dog", "Mở Hot dog: dễ nướng, khó cháy", new[] { Effects.Unlock("hot-dog") }),
                    ("shake", "Máy sữa lắc", "Mở Sữa lắc: cầm ly rồi lắc chuột", new[] { Effects.Unlock("shake") }),
                    ("combo", "Combo", "Thêm ô menu thứ 4", new[] { Effects.MenuSlots(4) }),
                    ("freezer", "Tủ đông", "Đồ thừa không hỏng nữa", new[] { Effects.KeepsFoodFresh() }),
                    ("triple", "Burger ba tầng", "Mở Burger ba tầng", new[] { Effects.Unlock("triple") }))
                .Branch(UpgradeBranch.Kitchen, 2500,
                    ("tray", "Khay 4 món", "Cầm 4 món cùng lúc", new[] { Effects.HandSize(4) }),
                    ("auto-fryer", "Máy chiên tự động", "Tự làm khoai, nước ngọt, sữa lắc", new[]
                    {
                        Effects.Machine(new MachineSpec("auto-fryer", "Máy chiên tự động", 9, "fries", "soda", "shake", "long-fries", "cosmic-fries"))
                    }),
                    ("helper", "Phụ bếp", "Tự làm các món đơn giản", new[]
                    {
                        Effects.Machine(new MachineSpec("helper", "Phụ bếp", 11, "classic", "cheeseburger", "garden", "hot-dog", "bacon-burger"))
                    }),
                    ("giant-spatula", "Xẻng khổng lồ", "Vỉ 12 chỗ, lật cả vỉ một lần", new[] { Effects.GriddleSlots(12), Effects.FlipWidth(12) }))
                .Branch(UpgradeBranch.Shop, 2500,
                    ("tables", "Thêm 4 bàn", "Thêm 4 chỗ và 20% khách", new[] { Effects.Spots(4) }),
                    ("billboard", "Bảng quảng cáo", "Thêm 20% khách", Nothing),
                    ("live-music", "Nhạc sống", "Thêm 20% khách, chờ lâu hơn 20%", new[] { Effects.Patience(1.2f) }),
                    ("bus-park", "Bãi đỗ xe buýt", "Thêm 20% khách", Nothing))
                .ToArray(),
            Customers = new[]
            {
                new CustomerProfile("tourists", "Đoàn du lịch", 75, 0.1, spawnWeight: 0.35, groupSize: 5),
                new CustomerProfile("reviewer", "Food reviewer", 70, 0.1, spawnWeight: 0.45, priceFactor: 3, onlyPerfect: true)
            },
            RegularLines = new[]
            {
                "Năm đồng. Ủa, giá đổi rồi hả? Kệ.",
                "Bức tường đâu rồi? Thôi, thoáng.",
                "Mùi sốt này... lâu lắm rồi mới gặp lại.",
                "Ông nội con mà thấy chắc cười. Hoặc bỏ trốn."
            }
        };
    }
}
