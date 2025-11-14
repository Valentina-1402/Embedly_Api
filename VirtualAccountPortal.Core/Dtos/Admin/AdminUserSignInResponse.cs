namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class AdminUserSignInResponse : BaseApiResponse
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public bool? IsAdmin { get; set; }
        public bool? IsInitiator { get; set; }
        public bool? IsApprover { get; set; }

        public string? Gender { get; set; }

        //public string Location { get; set; } = string.Empty;
        public int? LoginCount { get; set; }
    }

    public class AuthURLResponseModel
    {
        public string? EmailAddress { get; set; }
        public string? PhoneNo { get; set; }
        public bool IsSuccessful { get; set; }
    }
}