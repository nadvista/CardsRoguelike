using Game.Interfaces.Actors;

namespace Game.Core.Interfaces.Cards
{
    public interface ICardsManager<in TCardKey> where TCardKey : ICardKey
    {
        public void PlayCard(IActor from, IActor to, TCardKey cardKey);
    }
}
