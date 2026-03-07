using Assets.Game.App.Params.Modifiers.Concreete;
using Game.Interfaces.Params.Modifiers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Assets.Game.App.Params.Modifiers.Fabrics
{
    public class AutomaticModifiersFabric : BaseModifiersFabric
    {
        protected override IEnumerable<IModifier> CreateModifiers()
        {
            var interfaceType = typeof(IModifier);
            var supportedTypes = typeof(AddValueModifier).Assembly
                .GetTypes()
                .Where(t => interfaceType.IsAssignableFrom(t)
                    && t.IsInterface == false
                    && t.IsAbstract == false
                    && t.IsGenericType == false);

            var instances = supportedTypes.Select(t => (IModifier)Activator.CreateInstance(t));
            return instances;
        }
    }
}
