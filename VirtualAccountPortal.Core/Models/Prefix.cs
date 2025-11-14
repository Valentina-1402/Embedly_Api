using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class Prefix : BaseEntity
    {
        public string PrefixNumber { get; set; }
        public Guid AccountUserId { get; set; }

        public virtual AccountUser? AccountUsers { get; set; }
    }
}