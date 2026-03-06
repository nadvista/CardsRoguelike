using Game.Core.Interfaces.Restart;
using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;

namespace Game.Interfaces.Params
{
    public interface IParam : IResetable
    {
        public event Action<IParam> OnChange;
        public event Action<IParam, ParamModifierData> OnModifierApplied;
        public event Action<IParam, ParamModifierData> OnModifierRemoved;

        public float BaseValue { get; }
        public float Value { get; }
        public float MinValue { get; }
        public float MaxValue { get; }

        public IEnumerable<ParamModifierData> Modifiers { get; }

        public bool HasModifier(ParamModifierData modifier);
        public void AddModifier(ParamModifierData modifier);
        public void RemoveModifier(ParamModifierData modifier);

        public void RecalculateModifiers();
    }
}
