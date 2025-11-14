namespace VirtualAccountPortal.Shared.Responses
{
    public class UserResponseModel : BaseApiResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime LastLoginActivity { get; set; }
        public int LoginCount { get; set; }
        public bool IsLockedOut { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsActive { get; set; }
    }

    public class AdminUserDto
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string UserName { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiryTime { get; set; }
        public DateTime LastLoginActivity { get; set; }
        public int LoginCount { get; set; }
        public bool IsLockedOut { get; set; }
        public bool IsAdmin { get; set; }
        public bool? IsFirstTimeLogin { get; set; }
        public bool IsInitiator { get; set; }
        public bool IsAppover { get; set; }
        public bool IsActive { get; set; }
        public bool IsLogin { get; set; }
    }
}