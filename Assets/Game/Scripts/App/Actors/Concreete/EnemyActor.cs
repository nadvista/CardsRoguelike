using Game.Interfaces.Params;

namespace Game.App.Actors.Concreete
{
    public class EnemyActor : BaseActor
    {
        public EnemyActor(IParam healthParam, IParamsContainer<IParamKey> paramsContainer) : base(healthParam, paramsContainer)
        {
        }
    }
}
