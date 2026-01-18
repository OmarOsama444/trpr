using Modules.Users.Domain.Abstractions;
using Modules.Users.Domain.ValueObjects;

namespace Modules.Users.Domain.Entities
{
    public class Profile : Entity
    {
        public Guid Id { get; set; }
        public virtual User User { get; set; } = default!;
        public StrangerRelationStatus CanRequestFriend { get; set; } = StrangerRelationStatus.Anonymos;
        public StrangerRelationStatus AutoAcceptFriend { get; set; } = StrangerRelationStatus.None;
    }
}