using VirtualAccountPortal.Shared.Abstraction;
using VirtualAccountPortal.Shared.Enums;

namespace VirtualAccountPortal.Core.Models
{
    public class ProfileAttachement : BaseEntity
    {
        public string? ReasonForDeline { get; set; }
        public int? Prefix { get; set; }
        public string? Status { get; set; }
        public OnboardingStatus OnboardingStatus { get; set; }
        public virtual AccountUser? User { get; set; }
    }
}