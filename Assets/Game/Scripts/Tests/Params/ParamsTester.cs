using Game.App.Params;
using Game.Interfaces.Params;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Tests.Params
{
    public class ParamsTester : MonoBehaviour
    {
        struct ParamKey : IParamKey
        {
            public int Key;
            public override int GetHashCode()
            {
                return Key.GetHashCode();
            }
        }

        public void Start()
        {
            var paramA = new Param(0, 10, 5);
            var paramAKey = new ParamKey { Key = 0 };

            var paramB = new Param(1, 10, 2);
            var paramBKey = new ParamKey { Key = 1 };

            var noneParamKey = new ParamKey() { Key = -1 };

            var paramsData = new KeyValuePair<ParamKey, IParam>[] 
            { 
                new KeyValuePair<ParamKey, IParam>(paramAKey, paramA),
                new KeyValuePair<ParamKey, IParam>(paramBKey, paramB)
            };

            var paramsContainer = new ParamsContainer<ParamKey>(paramsData);

            Debug.Assert(paramsContainer.HasParam(paramAKey));
            Debug.Assert(paramsContainer.HasParam(paramBKey));

            Debug.Assert(paramsContainer.HasParam(noneParamKey) == false);

            Debug.Assert(paramsContainer.TryGetParam(paramAKey, out var testParamA) && testParamA.Value == paramA.Value);
            Debug.Assert(paramsContainer.TryGetParam(paramBKey, out var testParamB) && testParamB.Value == paramB.Value);
            Debug.Assert(paramsContainer.TryGetParam(noneParamKey, out var testNoneParam) == false);
        }
    }
}