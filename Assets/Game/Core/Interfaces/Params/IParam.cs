using Game.Core.Interfaces.Restart;
using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;

namespace Game.Interfaces.Params
{
    public interface IParam : IResetable
    {
        public event Action<IParam> OnChange;
        public event Action<IParam, IModifier> OnModifierApplied;
        public event Action<IParam, IModifier> OnModifierRemoved;

        public float Value { get; }
        public float MinValue { get; }
        public float MaxValue { get; }

        public IEnumerable<IModifier> Modifiers { get; }

        public bool HasModifier(IModifier modifier);
        public void AddModifier(IModifier modifier);
        public void RemoveModifier(IModifier modifier);

        public void RecalculateModifiers();
    }
}
