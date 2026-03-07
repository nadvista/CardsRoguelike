namespace Game.Core.Interfaces.Tags
{
    public interface ITagsFabric
    {
        public T GetTag<T>() where T : ITag;
    }
}