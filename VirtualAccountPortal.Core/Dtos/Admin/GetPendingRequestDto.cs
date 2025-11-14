using VirtualAccountPortal.Shared.Enums;

namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class GetPendingRequestDto
    {
        public string BusinessName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime RequestDate { get; set; }
        public string PhoneNumber { get; set; }
        public Guid AccountUserId { get; set; }
        public string Status { get; set; }
        public string OnboardingStatus { get; set; }
        public bool? InitiatorConfirmation { get; set; }
        public bool? ApproverConfirmation { get; set; }
        public DateTime AddedDate { get; set; }
        public string AccountNumber { get; set; }
        public string Prefix { get; set; }
        public string SterlingAccountNumber { get; set; }
    }

    public class GetApprovedRequestDto
    {
        public string BusinessName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string Status { get; set; }
        public string PhoneNumber { get; set; }
        public Guid AccountUserId { get; set; }
        public string OnboardingStatus { get; set; }
        public bool? InitiatorConfirmation { get; set; }
        public bool? ApproverConfirmation { get; set; }
        public DateTime AddedDate { get; set; }
        public string AssignedPrefix { get; set; }
        public string AccountNumber { get; set; }
    }

    public class GetReturnedRequestDto
    {
        public string BusinessName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime ReturnedDate { get; set; }
        public string Reason { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountNumber { get; set; }
        public Guid AccountUserId { get; set; }
        public string OnboardingStatus { get; set; }
        public bool? InitiatorConfirmation { get; set; }
        public bool? ApproverConfirmation { get; set; }
        public DateTime AddedDate { get; set; }
    }

    public class GetApprovedApproverRequestDto
    {
        public string BusinessName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string AssignedPrefix { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountNumber { get; set; }
        public Guid AccountUserId { get; set; }
        public string OnboardingStatus { get; set; }
        public bool? InitiatorConfirmation { get; set; }
        public bool? ApproverConfirmation { get; set; }
        public DateTime AddedDate { get; set; }
    }
}