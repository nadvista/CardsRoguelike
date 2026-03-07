using Game.Core.Interfaces.Tags;
using Game.Interfaces.Actors;
using Game.Interfaces.Params;
using System;

namespace Game.App.Actors
{
    public class BaseActor : IActor
    {
        public event Action<IActor> OnDie;

        public IParam HealthParam => _healthParam;
        public IParamsContainer<IParamKey> ParamsContainer => _paramsContainer;

        public ITagsKeeper TagsKeeper => throw new NotImplementedException();

        private readonly IParam _healthParam;
        private readonly IParamsContainer<IParamKey> _paramsContainer;

        public BaseActor(IParam healthParam, IParamsContainer<IParamKey> paramsContainer)
        {
            _healthParam = healthParam;
            _paramsContainer = paramsContainer;
        }
    }
}
