using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class AccountGenerated : BaseEntity
    {
        public Guid AccountUserId { get; set; }

        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string AccountNumber { get; set; }
        public string Prefix { get; set; }

        public string? BusinessName { get; set; }
        public virtual AccountUser? User { get; set; }
    }
}