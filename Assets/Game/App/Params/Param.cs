using Game.Core.Interfaces.Restart;
using Game.Interfaces.Params;
using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.App.Params
{
    public class Param : IParam
    {
        public float Value { get; private set; }

        public float MinValue => _maxValue;

        public float MaxValue => _maxValue;

        public IEnumerable<IModifier> Modifiers => _modifiers;

        public event Action<IParam> OnChange;
        public event Action<IParam, IModifier> OnModifierApplied;
        public event Action<IParam, IModifier> OnModifierRemoved;
        public event Action<IResetable> OnRestart;

        private readonly float _minValue;
        private readonly float _maxValue;
        private readonly float _baseValue;

        private List<IModifier> _modifiers = new();

        public Param(float min, float max, float value)
        {
            _minValue = min;
            _maxValue = max;
            _baseValue = Mathf.Clamp(value, min, max);

            Value = _baseValue;
        }

        public void AddModifier(IModifier modifier)
        {
            _modifiers.Add(modifier);
            RecalculateModifiers();

            OnModifierApplied?.Invoke(this, modifier);
        }
        public void RemoveModifier(IModifier modifier)
        {
            if (HasModifier(modifier) == false)
                return;

            _modifiers.Remove(modifier);
            RecalculateModifiers();

            OnModifierRemoved?.Invoke(this, modifier);
        }
        public bool HasModifier(IModifier modifier)
        {
            return _modifiers.Contains(modifier);
        }
        public void RecalculateModifiers()
        {
            var newValue = _baseValue;
            foreach(var modifier in _modifiers)
                newValue = modifier.Modify(newValue);

            newValue = Mathf.Clamp(newValue, _minValue, _maxValue);
            Value = newValue;

            OnChange?.Invoke(this);
        }

        public void Reset()
        {
            _modifiers.Clear();
            Value = _baseValue;
            OnChange?.Invoke(this);
        }
    }
}