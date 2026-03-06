using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;

namespace Game.Interfaces.Params
{
    public interface IParamsContainer<in TKey> where TKey : IParamKey
    {
        public event Action<IParam> OnParamChanged;

        public IEnumerable<IParam> GetParams();

        public bool HasParam(TKey key);
        public T GetParam<T>(TKey key) where T : IParam;
    }
}
