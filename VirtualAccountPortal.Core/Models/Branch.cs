using VirtualAccountPortal.Shared.Abstraction;
using VirtualAccountPortal.Shared.Enums;

namespace VirtualAccountPortal.Core.Models
{
    public class Branch : BaseEntity
    {
        public Guid AccountUserId { get; set; }
        public string? BranchName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? Prefix { get; set; }
        public NotificationType NotificationType { get; set; }
        public virtual AccountUser? User { get; set; }
    }
}