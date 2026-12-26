using System.Linq;
using CookingJourney.Core;

namespace CookingJourney.Game
{
    /// <summary>A save that is gone when the game closes. Tests and the benchmark use it to leave the player's save alone.</summary>
    public sealed class MemorySaveStore : ISaveStore
    {
        public SaveData Data { get; set; }

        public SaveData Load() => Data;
        public void Save(SaveData data) => Data = data;
        public void Delete() => Data = null;

        /// <summary>A save at the start of an act, with every upgrade up to it.</summary>
        public static MemorySaveStore AtAct(int act, double money = 1e15)
        {
            GameContent content = GameCatalog.Create();
            SaveData data = content.NewGame();
            data.Act = act;
            data.Money = money;
            data.Debt = content.Acts[act].Debt;
            data.Upgrades = content.Acts.Take(act + 1).SelectMany(reached => reached.Upgrades).Select(upgrade => upgrade.Id).ToArray();
            return new MemorySaveStore { Data = data };
        }
    }
}
