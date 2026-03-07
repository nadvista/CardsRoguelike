using Game.Interfaces.Params.Modifiers;

namespace Assets.Game.App.Params.Modifiers.Concreete
{
    public class MultiplyModifier : IModifier
    {
        public float Modify(float lastValue, float modifierValue)
        {
            return lastValue * modifierValue;
        }
    }
}
