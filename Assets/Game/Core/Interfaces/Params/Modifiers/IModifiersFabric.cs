using Game.Interfaces.Params.Modifiers;

namespace Game.Interfaces.Params.Modifiers
{

    public interface IModifiersFabric
    {
        public T GetModifier<T>() where T : IModifier;
    }
}
