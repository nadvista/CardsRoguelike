using Game.Core.Interfaces.Restart;
using Game.Interfaces.Params;
using System.Collections.Generic;
using System;

namespace Game.App.Params
{
    public class ParamsContainer<TParamKey> : IParamsContainer<TParamKey> where TParamKey : IParamKey
    {
        public event Action<IParam> OnParamChanged;
        public event Action<IResetable> OnRestart;

        private readonly Dictionary<TParamKey, IParam> _params = new();

        public ParamsContainer(KeyValuePair<TParamKey, IParam>[] datas)
        {
            InitializeParams(datas);
        }

        private void InitializeParams(KeyValuePair<TParamKey, IParam>[] datas)
        {
            foreach (var data in datas)
            {
                _params.Add(data.Key, data.Value);
                data.Value.OnChange += OnParamChanged;
            }
        }

        public bool TryGetParam(TParamKey key, out IParam param)
        {
            if(HasParam(key) == false)
            {
                param = default;
                return false;
            }

            param = _params[key];
            return true;
        }
        public IEnumerable<IParam> GetParams()
        {
            return _params.Values;
        }
        public bool HasParam(TParamKey key)
        {
            return _params.ContainsKey(key);
        }

        public void Reset()
        {
            foreach(var param in GetParams())
            {
                param.Reset();
            }
        }

        public void Dispose()
        {
            foreach (var param in GetParams())
            {
                param.OnChange -= OnParamChanged;
            }
        }
    }
}