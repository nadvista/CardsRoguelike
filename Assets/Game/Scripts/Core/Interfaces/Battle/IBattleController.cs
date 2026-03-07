using Game.Core.Interfaces.Cards;
using Game.Core.Interfaces.Restart;
using Game.Core.Interfaces.Steps;
using Game.Interfaces.Actors;
using System;

namespace Game.Core.Interfaces.Battle
{
    public interface IBattleController : IResetable
    {
        public event Action<BattleResult> OnBattleEnd;
        public ICardsManager<ICardKey> CardsManager { get; }
        public IStepsHandler StepsHandler { get; }

        public IActor Player { get; }
        public IActor Enemy { get; }

        public bool IsPlaying { get; }

        public void StartBattle();
    }
}