namespace VirtualAccountPortal.Shared.Models
{
    public class UserClaims
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
        public bool IsInitiator { get; set; }
        public bool IsAppover { get; set; }
        public bool IsCooperateAdmin { get; set; }
        public bool IsCooperateViewer { get; set; }
        public bool IsRootAdmin { get; set; }
        public DateTime? LastLoginActivity { get; set; }
        public string ClientIp { get; set; }
    }
}