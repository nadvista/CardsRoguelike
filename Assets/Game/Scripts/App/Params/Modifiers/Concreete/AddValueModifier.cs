using Game.Interfaces.Params.Modifiers;

namespace Assets.Game.App.Params.Modifiers.Concreete
{
    public class AddValueModifier : IModifier
    {
        public float Modify(float lastValue, float modifierValue)
        {
            return lastValue + modifierValue;
        }
    }
}
