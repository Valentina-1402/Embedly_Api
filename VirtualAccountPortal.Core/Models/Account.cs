using VirtualAccountPortal.Shared.Abstraction;

namespace VirtualAccountPortal.Core.Models
{
    public class Account : BaseEntity
    {
        public string BusinessName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string BusinessCategory { get; set; } = string.Empty;

        public string? NameEnquiryUrl { get; set; } = string.Empty;

        public string? ApiKey { get; set; } = string.Empty;
        public string? OneTimePassword { get; set; } = string.Empty;
        public string? OnboardingStatus { get; set; }
        public string? FundsTransferUrl { get; set; } = string.Empty;
        public string? Avatar { get; set; } = string.Empty;
        public bool IsIntegratedPartner { get; set; } = false;
        public bool? UploadedFiles { get; set; } = false;
        public string? AssignedPrefix { get; set; } = string.Empty;
        public bool? InitiatorConfirmation { get; set; } = false;
        public bool? ApproverConfirmation { get; set; } = false;
        public bool? IsReturned { get; set; } = false;
        public string? Reason { get; set; } = string.Empty;
        public long? AccountGeneratedCount { get; set; } = 0;
        public string? InitiatorEmail { get; set; }
        public string? ApproverEmail { get; set; }
        public string? RejectedByEmailInitiator { get; set; }
        public string? RejectedByEmailApprover { get; set; }
        public string? SterlingAccountNumber { get; set; } = string.Empty;
        public virtual AccountUser? AccountUsers { get; set; }
    }
}