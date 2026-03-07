using Game.Core.Interfaces.Restart;
using System;

namespace Game.Core.Interfaces.Steps
{
    public interface IStepsManager : IResetable
    {
        public event Action<IStepsManager> OnNewStep;
        public int CurrentStep { get; }

        public void NextStep();

        public bool HasStepsHandler(IStepsHandler handler);
        public void AddStepsHandler(IStepsHandler handler);
        public void RemoveStepsHandler(IStepsHandler handler);
    }
}
