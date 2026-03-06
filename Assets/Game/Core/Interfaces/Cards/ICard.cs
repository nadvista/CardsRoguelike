using Game.Interfaces.Actors;

namespace Game.Core.Interfaces.Cards
{
    public interface ICard
    {
        public void Play(IActor from, IActor to);
    }
}
