namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class GetPartnerDetailsDto
    {
        public string BusinessName { get; set; }
        public string EmailAddress { get; set; }
        public DateTime OnboardingDate { get; set; }
        public string AccountNumber { get; set; }
        public string AssignedPrefix { get; set; }
        public int AccountGenerated { get; set; }
        public int BranchAdded { get; set; }
    }
}