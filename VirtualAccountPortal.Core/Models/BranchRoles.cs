using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class BranchRoles : BaseEntity
    {
        public Guid RoleId { get; set; }
        public Guid BranchId { get; set; }
        public string? AssignedBy { get; set; } = string.Empty;

        public virtual Roles? Role { get; set; }
        public virtual Branch? Branch { get; set; }
    }
}