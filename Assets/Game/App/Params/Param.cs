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
        public float BaseValue => _baseValue;
        public float Value { get; private set; }
        public float MinValue => _maxValue;
        public float MaxValue => _maxValue;

        public IEnumerable<ParamModifierData> Modifiers => _modifiers;

        public event Action<IParam> OnChange;
        public event Action<IParam, ParamModifierData> OnModifierApplied;
        public event Action<IParam, ParamModifierData> OnModifierRemoved;
        public event Action<IResetable> OnRestart;

        private readonly float _minValue;
        private readonly float _maxValue;
        private readonly float _baseValue;

        private readonly List<ParamModifierData> _modifiers = new();

        public Param(float min, float max, float value)
        {
            _minValue = min;
            _maxValue = max;
            _baseValue = Mathf.Clamp(value, min, max);

            Value = _baseValue;
        }

        public void AddModifier(ParamModifierData modifierData)
        {
            _modifiers.Add(modifierData);
            RecalculateOneModifier(modifierData);

            OnModifierApplied?.Invoke(this, modifierData);
        }
        public void RemoveModifier(ParamModifierData modifier)
        {
            if (HasModifier(modifier) == false)
                return;

            _modifiers.Remove(modifier);
            RecalculateModifiers();

            OnModifierRemoved?.Invoke(this, modifier);
        }
        public bool HasModifier(ParamModifierData modifier)
        {
            return _modifiers.Contains(modifier);
        }
        public void RecalculateModifiers()
        {
            Value = _baseValue;
            foreach(var modifierData in Modifiers)
                RecalculateOneModifier(modifierData, false);

            Value = Mathf.Clamp(Value, _minValue, _maxValue);

            OnChange?.Invoke(this);
        }
        public void Reset()
        {
            _modifiers.Clear();
            Value = _baseValue;

            OnChange?.Invoke(this);
            OnRestart?.Invoke(this);
        }

        private void RecalculateOneModifier(ParamModifierData data, bool clamp = true)
        {
            Value = data.Modifier.Modify(Value, data.ModifierValue);
            if(clamp)
                Value = Mathf.Clamp(Value, _minValue, _maxValue);
        }
    }
}