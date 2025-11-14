namespace VirtualAccountPortal.Core.Models
{
    public class InitiatorApproverAuditLog
    {
        [Key]
        public long Id { get; set; }

        public string Activity { get; set; }
        public string User { get; set; }
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;
        public bool? IsInitiator { get; set; }
        public bool? IsApprover { get; set; }
        public string IpAddress { get; set; }
    }
}