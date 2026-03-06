using Game.Core.Interfaces.Restart;
using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;

namespace Game.Interfaces.Params
{
    public interface IParamsContainer<in TKey> : IResetable, IDisposable where TKey : IParamKey
    {
        public event Action<IParam> OnParamChanged;

        public IEnumerable<IParam> GetParams();

        public bool HasParam(TKey key);
        public bool TryGetParam(TKey key, out IParam param);
    }
}
