namespace VirtualAccountPortal.Core.Models
{
    public class UserValidation
    {
        [Key]
        public Guid Id { get; set; }

        public string? EmailAddress { get; set; }
        public string? CurrentSessionId { get; set; }
        public string? Browser { get; set; }
        public bool IsSessionActive { get; set; } = false;
        public DateTime CreatedDate { get; set; }
        public DateTime? ExpiresIn { get; set; }
    }
}