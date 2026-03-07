using Game.Core.Interfaces.Tags;
using Game.Interfaces.Params;
using System;

namespace Game.Interfaces.Actors
{
    public interface IActor
    {
        public event Action<IActor> OnDie;

        public IParam HealthParam { get; }
        public IParamsContainer<IParamKey> ParamsContainer { get; }

        public ITagsKeeper TagsKeeper { get; }
    }
}
