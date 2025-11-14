using VirtualAccountPortal.Shared.Enums;

namespace VirtualAccountPortal.Core.Dtos.Branches
{
    public class CreateBranchDto
    {
        [Required]
        public Guid AccountUserId { get; set; }

        [Required]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public Guid RoleId { get; set; }

        [Required]
        public NotificationType NotificationType { get; set; }
    }

    public class GetBranchDto
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public string? BranchName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; } = string.Empty;
        public string? Prefix { get; set; }
        public Guid RoleId { get; set; }
    }

    public class UpdateBranchRole
    {
        [Required]
        public Guid RoleId { get; set; }

        [Required]
        public Guid BranchId { get; set; }
    }
}