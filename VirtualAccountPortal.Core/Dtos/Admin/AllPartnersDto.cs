namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class AllPartnersDto
    {
        public Guid AccountId { get; set; }
        public string BusinessName { get; set; }
        public DateTime OnboardedDate { get; set; }
        public long? AccountGenerated { get; set; }
        public string PhoneNumber { get; set; }
        public Guid AccountUserId { get; set; }
        public string Email { get; set; }
    }
}