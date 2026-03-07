using Game.Interfaces.Params;

namespace Game.App.Actors.Concreete
{
    public class PlayerActor : BaseActor
    {
        public PlayerActor(IParam healthParam, IParamsContainer<IParamKey> paramsContainer) : base(healthParam, paramsContainer)
        {
        }
    }
}
