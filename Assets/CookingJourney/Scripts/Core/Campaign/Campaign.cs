using System;
using System.Collections.Generic;
using System.Linq;

namespace CookingJourney.Core
{
    public enum Ending { None, KeptRecipe, ReturnedRecipe }

    /// <summary>The road from the first debt to an ending. Paying a creditor always moves it forward.</summary>
    public sealed class Campaign
    {
        private readonly GameContent content;
        private readonly Debt debt;

        public Campaign(GameContent content, Debt debt, SaveData save)
        {
            this.content = content;
            this.debt = debt;
            ActIndex = save.Act;
            ActStartDay = Math.Max(1, save.ActStartDay);
            EndlessLevel = save.EndlessLevel;
            Ending = save.Ending;
            debt.PaidOff += MoveOn;
        }

        public int ActIndex { get; private set; }
        public int ActStartDay { get; private set; }

        /// <summary>Zero until the recipe is kept, then the number of the current endless creditor.</summary>
        public int EndlessLevel { get; private set; }
        public Ending Ending { get; private set; }
        public bool IsEpilogueOver { get; private set; }

        public Act Act => content.Acts[ActIndex];
        public IEnumerable<Act> ReachedActs => content.Acts.Take(ActIndex + 1);
        public bool IsEndless => Ending == Ending.KeptRecipe;
        public bool IsEpilogue => Ending == Ending.ReturnedRecipe;
        public bool MustChooseEnding => Ending == Ending.None && IsLastAct && debt.IsPaid;
        public string Creditor => IsEndless ? content.Endless.CreditorName(EndlessLevel) : Act.Creditor;
        public double OriginalDebt => IsEndless ? content.Endless.DebtAt(EndlessLevel) : Act.Debt;

        /// <summary>How much of the current debt is gone, from 0 to 1. Unpaid bills can make a debt larger than it began.</summary>
        public double PaidShare => Math.Max(0, 1 - debt.Remaining / OriginalDebt);

        /// <summary>Where the player is in the story, in a few words.</summary>
        public string Describe()
        {
            if (IsEpilogue) return "Quầy cũ";
            return IsEndless ? $"Vô tận, chủ nợ thứ {EndlessLevel}" : $"Chặng {ActIndex + 1}: {Act.Title}";
        }

        private bool IsLastAct => ActIndex == content.Acts.Count - 1;

        /// <summary>Raised when the restaurant itself changes: a new act, or an ending.</summary>
        public event Action StageChanged;
        public event Action<Act> ActStarted;
        public event Action EndingReached;
        public event Action EndlessCreditorPaid;
        public event Action EpilogueFinished;

        /// <summary>Tells the campaign which day it is, so that a new act knows when it began.</summary>
        public Func<int> CurrentDay { get; set; } = () => 1;

        /// <summary>Goes on forever with ever larger debts. Also possible after having returned the recipe.</summary>
        public void KeepRecipe()
        {
            Ending = Ending.KeptRecipe;
            IsEpilogueOver = false;
            EndlessLevel = Math.Max(1, EndlessLevel);
            ActStartDay = CurrentDay();
            if (debt.IsPaid) debt.StartNew(OriginalDebt);
            StageChanged?.Invoke();
        }

        /// <summary>Gives everything back. What remains is the small counter and one customer.</summary>
        public void ReturnRecipe()
        {
            Ending = Ending.ReturnedRecipe;
            StageChanged?.Invoke();
        }

        public void FinishEpilogue()
        {
            IsEpilogueOver = true;
            EpilogueFinished?.Invoke();
        }

        private void MoveOn()
        {
            if (IsEpilogue) return;
            if (IsEndless)
            {
                EndlessLevel++;
                ActStartDay = CurrentDay();
                debt.StartNew(OriginalDebt);
                EndlessCreditorPaid?.Invoke();
            }
            else if (IsLastAct) EndingReached?.Invoke();
            else StartNextAct();
        }

        private void StartNextAct()
        {
            ActIndex++;
            ActStartDay = CurrentDay();
            debt.StartNew(Act.Debt);
            StageChanged?.Invoke();
            ActStarted?.Invoke(Act);
        }
    }
}
