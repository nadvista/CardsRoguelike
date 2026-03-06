using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;

namespace Assets.Game.App.Params.Modifiers.Fabrics
{
    public abstract class BaseModifiersFabric : IModifiersFabric
    {
        private readonly Dictionary<Type, IModifier> _modifiers = new();

        public BaseModifiersFabric()
        {
            InitializeInstances();
        }

        public T GetModifier<T>() where T : IModifier
        {
            var modifierType = typeof(T);
            if (_modifiers.ContainsKey(modifierType) == false)
                throw new KeyNotFoundException($"Modifier of type {modifierType} is unsupported");

            return (T)_modifiers[modifierType];
        }
        protected abstract IEnumerable<IModifier> CreateModifiers();
        private void InitializeInstances()
        {
            var modifiers = CreateModifiers();
            foreach (var modifier in modifiers)
            {
                _modifiers.Add(modifier.GetType(), modifier);
            }
        }
    }
}
