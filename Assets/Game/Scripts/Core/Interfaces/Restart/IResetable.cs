using System;

namespace Game.Core.Interfaces.Restart
{
    public interface IResetable
    {
        public event Action<IResetable> OnRestart;
        public void Reset();
    }
}
