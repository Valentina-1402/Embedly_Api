namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class InitiatorApproverDto
    {
        public long Id { get; set; }

        public string Activity { get; set; }
        public string User { get; set; }
        public DateTime DateAdded { get; set; }
        public string IpAddress { get; set; }
        public string Role { get; set; }
    }
}