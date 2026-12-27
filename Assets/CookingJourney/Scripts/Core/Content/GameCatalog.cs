using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    /// <summary>The whole game as data. Numbers come from docs/design/game-design.md.</summary>
    public static class GameCatalog
    {
        private static readonly string[] EndlessCreditors =
        {
            "Hội Cổ Đông của Mặt Trời", "Thần Số Học", "Quỹ Đầu Tư Hố Đen", "Chính Bạn, Quý Sau", "Người Viết Ra Các Định Luật",
            "Công ty Cho Thuê Thời Gian", "Con Mèo Lượng Tử", "Phòng Kế Toán của Vũ Trụ Bên Cạnh"
        };

        public static GameContent Create()
        {
            Act[] acts = { ActOne.Create(), ActTwo.Create(), ActThree.Create(), ActFour.Create() };
            return new GameContent
            {
                Acts = acts,
                Endless = CreateEndless(acts[acts.Length - 1]),
                PriceTiers = CreatePriceTiers(),
                Forecasts = CreateForecasts(),
                StartingRecipeId = "classic",
                StartingTier = 2,
                BasePrice = 5,
                BaseCustomers = 11,
                StartingMoney = 15,
                ServiceSeconds = 240,
                QuietDays = 3,
                PatienceOfCreditor = 12,
                StartingStock = new Dictionary<string, int> { ["bun"] = 36, ["patty"] = 18 }
            };
        }

        private static PriceTier[] CreatePriceTiers() => new[]
        {
            new PriceTier("Xả kho", 0.6, 2.4, 0),
            new PriceTier("Rẻ", 0.8, 1.5, 0),
            new PriceTier("Thường", 1, 1, 0.05),
            new PriceTier("Đắt", 1.3, 1, 0.5),
            new PriceTier("Chém", 1.6, 1, 0.75)
        };

        private static Forecast[] CreateForecasts() => new[]
        {
            new Forecast("quiet", "Không có gì lạ", "Một ngày bình thường"),
            new Forecast("bus", "Xe buýt du lịch ghé phố", "Khách +60%", demandFactor: 1.6),
            new Forecast("diet", "Ngày ăn kiêng", "Món có rau bán gấp đôi, món chiên giảm nửa", appetite: DietAppetite),
            new Forecast("payday", "Lương về", "Không ai chê đắt, giá nào cũng mua", ignoresHighPrices: true),
            new Forecast("rain", "Mưa lớn", "Khách −30%, kiên nhẫn +50%", demandFactor: 0.7, patienceFactor: 1.5f),
            new Forecast("meat-price", "Nguyên liệu tăng giá", "Chi phí nguyên liệu gấp đôi", ingredientCostFactor: 2),
            new Forecast("inspector", "Thanh tra ghé quán", "Món hoàn hảo tip gấp đôi", tipFactor: 2),
            new Forecast("outage", "Cúp điện luân phiên", "Máy móc nghỉ 1 phút giữa ca, khách thông cảm hơn 20%",
                patienceFactor: 1.2f, outageSeconds: 60)
        };

        private static double DietAppetite(Recipe recipe)
        {
            if (recipe.IngredientIds.Contains("lettuce")) return 2;
            return recipe.IngredientIds.Any(id => id.EndsWith("fries")) ? 0.5 : 1;
        }

        private static EndlessContent CreateEndless(Act lastAct) => new EndlessContent
        {
            DebtAt = level => lastAct.Debt * Math.Pow(5, level),
            CreditorName = level => EndlessCreditors[(level - 1) % EndlessCreditors.Length],
            UpgradeAt = CreateEndlessUpgrade
        };

        private static Upgrade CreateEndlessUpgrade(UpgradeBranch branch, int level)
        {
            const double firstCost = 6e9;
            double cost = firstCost * Math.Pow(1.8, level - 1);
            string id = $"endless-{branch}-{level}";
            switch (branch)
            {
                case UpgradeBranch.Menu:
                    return new Upgrade(id, branch, $"Burger bậc {level + 24}", "Mọi món đắt hơn 30%", cost, Effects.Value(1.3));
                case UpgradeBranch.Kitchen:
                    return new Upgrade(id, branch, $"Máy móc đời {level + 4}", "Máy chạy nhanh hơn 10%, mọi món đắt hơn 10%", cost,
                        Effects.MachineSpeed(1.1f), Effects.Value(1.1));
                default:
                    return new Upgrade(id, branch, $"Danh tiếng cấp {level + 16}", "Khách trả thêm 20% vì nghe danh", cost, Effects.Value(1.2));
            }
        }
    }
}
