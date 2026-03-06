using Assets.Game.App.Params.Modifiers.Concreete;
using Assets.Game.App.Params.Modifiers.Fabrics;
using Game.App.Params;
using Game.Interfaces.Params;
using UnityEngine;

namespace Game.Tests.Params
{
    public class ModifiersTester : MonoBehaviour
    {
        private void Start()
        {
            var someParam = new Param(0, 10, 5);
            var modifiersFabric = new AutomaticModifiersFabric();

            var addModifier = modifiersFabric.GetModifier<AddValueModifier>();
            var multModifier = modifiersFabric.GetModifier<MultiplyModifier>();

            var add10Data = new ParamModifierData()
            {
                Modifier = addModifier,
                ModifierValue = 10f
            };
            var remove3Data = new ParamModifierData()
            {
                Modifier = addModifier,
                ModifierValue = -3f
            };
            var mult2Data = new ParamModifierData()
            {
                Modifier = multModifier,
                ModifierValue = 2f
            };
            var div3Data = new ParamModifierData()
            {
                Modifier = multModifier,
                ModifierValue = 1 / 3f
            };

            someParam.AddModifier(add10Data);
            Debug.Assert(someParam.Value == someParam.MaxValue);

            someParam.AddModifier(remove3Data);
            Debug.Assert(someParam.Value == someParam.MaxValue + remove3Data.ModifierValue);

            someParam.RemoveModifier(add10Data);
            Debug.Assert(someParam.Value == someParam.BaseValue + remove3Data.ModifierValue);

            someParam.Reset();
            Debug.Assert(someParam.Value == someParam.BaseValue);

            someParam.AddModifier(mult2Data);
            Debug.Assert(someParam.Value == someParam.MaxValue);

            someParam.AddModifier(div3Data);
            Debug.Assert(Mathf.Approximately(someParam.Value, someParam.MaxValue / 3));

            someParam.Reset();
            Debug.Assert(someParam.Value == someParam.BaseValue);
        }
    }
}