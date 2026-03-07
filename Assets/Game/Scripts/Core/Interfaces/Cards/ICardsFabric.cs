namespace Game.Core.Interfaces.Cards
{
    public interface ICardsFabric
    {
        public T GetCard<T>() where T : ICard;
    }
}
