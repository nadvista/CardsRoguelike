namespace Game.Core.Interfaces.Restart
{
    public interface IRestartablesManager : IResetable
    {
        public void AddRestartable(IResetable resetable);
        public void RemoveRestartable(IResetable resetable);
    }
}
