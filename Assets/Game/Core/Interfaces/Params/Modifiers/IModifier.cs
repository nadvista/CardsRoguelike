namespace Game.Interfaces.Params.Modifiers
{
    public interface IModifier
    {
        public float Modify(float lastValue, float modifierValue);
    }
}
