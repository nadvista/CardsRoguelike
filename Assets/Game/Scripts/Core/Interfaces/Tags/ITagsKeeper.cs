using Game.Core.Interfaces.Restart;
using System.Collections.Generic;

namespace Game.Core.Interfaces.Tags
{
    public interface ITagsKeeper : IResetable
    {
        public IEnumerable<ITag> Tags { get; }
        
        public bool HasTag(ITag tag);
        public void ApplyTag(ITag tag);
        public void RemoveTag(ITag tag);
    }
}