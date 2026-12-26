using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>Act one, the burger counter. Numbers come from docs/design/game-design.md.</summary>
    public static class ActOneContent
    {
        private const double UpgradeCostGrowth = 1.7;

        public static GameContent Create() => new GameContent
        {
            Ingredients = CreateIngredients(),
            Recipes = CreateRecipes(),
            Upgrades = CreateUpgrades(),
            PriceTiers = CreatePriceTiers(),
            Customers = CreateCustomers(),
            Forecasts = CreateForecasts(),
            StartingRecipeId = "classic",
            StartingTier = 2,
            BasePrice = 5,
            BaseCustomers = 9,
            StartingMoney = 15,
            StartingDebt = 800,
            DailyBill = 5,
            ServiceSeconds = 240,
            CounterSpots = 4,
            QuietDays = 3,
            PatienceOfCreditor = 12,
            StartingStock = new Dictionary<string, int> { ["bun"] = 24, ["patty"] = 12 }
        };

        private static Ingredient[] CreateIngredients() => new[]
        {
            new Ingredient("bun", "Bánh mì", 0.15),
            new Ingredient("patty", "Thịt", 0.95, new CookingCurve(5, 7, 10, 14), sides: 2),
            new Ingredient("cheese", "Phô mai", 0.25),
            new Ingredient("lettuce", "Xà lách", 0.2),
            new Ingredient("tomato", "Cà chua", 0.2),
            new Ingredient("fries", "Khoai tây", 0.8, new CookingCurve(9, 12, 16, 22)),
            new Ingredient("soda", "Nước ngọt", 0.5, new CookingCurve(1.4f, 2f, 2.8f, 3.6f))
        };

        private static Recipe[] CreateRecipes() => new[]
        {
            new Recipe("classic", "Burger cổ điển", 1, "bun", "patty", "bun"),
            new Recipe("cheeseburger", "Cheeseburger", 1.2, "bun", "patty", "cheese", "bun"),
            new Recipe("garden", "Burger rau", 1.4, "bun", "lettuce", "patty", "tomato", "bun"),
            new Recipe("fries", "Khoai chiên", 0.7, "fries"),
            new Recipe("soda", "Nước ngọt", 0.5, "soda")
        };

        private static Upgrade[] CreateUpgrades()
        {
            const double value = 1.3;
            const double demand = 1.2;
            return new[]
            {
                Branch(UpgradeBranch.Menu, 20,
                    ("cheese", "Phô mai", "Mở Cheeseburger", new[] { Effects.Unlock("cheeseburger"), Effects.Value(value) }),
                    ("garden", "Vườn rau", "Mở Burger rau", new[] { Effects.Unlock("garden"), Effects.Value(value) }),
                    ("fryer", "Bếp chiên", "Mở Khoai chiên", new[] { Effects.Unlock("fries"), Effects.Value(value) }),
                    ("fresh-meat", "Thịt tươi", "Mọi món đắt hơn", new[] { Effects.Value(value) }),
                    ("soda", "Máy nước ngọt", "Mở Nước ngọt, thêm ô menu thứ 3",
                        new[] { Effects.Unlock("soda"), Effects.MenuSlots(3), Effects.Value(value) }),
                    ("toasted-bun", "Bánh tự nướng", "Mọi món đắt hơn", new[] { Effects.Value(value) })),
                Branch(UpgradeBranch.Kitchen, 15,
                    ("griddle-3", "Chảo 3 chỗ", "Nướng 3 miếng cùng lúc", new[] { Effects.GriddleSlots(3) }),
                    ("shoes", "Giày chống trượt", "Đi nhanh hơn 30%", new[] { Effects.WalkSpeed(1.3f) }),
                    ("griddle-6", "Vỉ 6 chỗ", "Nướng 6 miếng cùng lúc", new[] { Effects.GriddleSlots(6) }),
                    ("wide-spatula", "Xẻng rộng", "Lật 2 miếng cạnh nhau", new[] { Effects.FlipWidth(2) })),
                Branch(UpgradeBranch.Shop, 15,
                    ("sign", "Sơn lại biển hiệu", "Thêm 20% khách", new[] { Effects.Demand(demand) }),
                    ("neon", "Đèn neon", "Thêm 20% khách", new[] { Effects.Demand(demand) }),
                    ("flyers", "Tờ rơi", "Thêm 20% khách", new[] { Effects.Demand(demand) }),
                    ("chairs", "Ghế chờ", "Thêm 20% khách, chờ lâu hơn 20%",
                        new[] { Effects.Demand(demand), Effects.Patience(1.2f) }))
            }.SelectMany(branch => branch).ToArray();
        }

        private static IEnumerable<Upgrade> Branch(UpgradeBranch branch, double firstCost,
            params (string id, string name, string description, Action<RestaurantStats>[] effects)[] steps) =>
            steps.Select((step, level) => new Upgrade(step.id, branch, step.name, step.description,
                Math.Round(firstCost * Math.Pow(UpgradeCostGrowth, level)), step.effects));

        private static PriceTier[] CreatePriceTiers() => new[]
        {
            new PriceTier("Xả kho", 0.6, 2.6),
            new PriceTier("Rẻ", 0.8, 1.5),
            new PriceTier("Thường", 1, 1),
            new PriceTier("Đắt", 1.3, 0.65),
            new PriceTier("Chém", 1.6, 0.4)
        };

        private static CustomerProfile[] CreateCustomers() => new[]
        {
            new CustomerProfile("neighbour", "Hàng xóm", 60, 0.1, spawnWeight: 4),
            new CustomerProfile("hurried", "Người vội", 35, 0.3, spawnWeight: 1),
            new CustomerProfile("mr-bay", "Ông Bảy", 90, 0, spawnWeight: 0, fixedRecipeId: "classic", fixedPrice: 5)
        };

        private static Forecast[] CreateForecasts() => new[]
        {
            new Forecast("quiet", "Không có gì lạ", "Một ngày bình thường"),
            new Forecast("bus", "Xe buýt du lịch ghé phố", "Khách +60%", demandFactor: 1.6),
            new Forecast("payday", "Lương về", "Giá cao không làm mất khách", ignoresHighPrices: true),
            new Forecast("rain", "Mưa lớn", "Khách −30%, kiên nhẫn +50%", demandFactor: 0.7, patienceFactor: 1.5f),
            new Forecast("meat-price", "Nguyên liệu tăng giá", "Chi phí nguyên liệu gấp đôi", ingredientCostFactor: 2),
            new Forecast("inspector", "Thanh tra ghé quán", "Món hoàn hảo tip gấp đôi", tipFactor: 2)
        };
    }
}
