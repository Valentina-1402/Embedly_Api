namespace VirtualAccountPortal.Shared.Models
{
    public class AppSettings
    {
        public static AppSettings Current;

        public AppSettings()
        {
            Current = this;
        }

        public BlobSettings? BlobSettings { get; set; }
        public JwtSettings? JwtSettings { get; set; }
        public OtpSettings OtpSettings { get; set; }
        public AccountSettings? AccountSettings { get; set; }
        public int PasswordLockCount { get; set; }
        public string? AESsecretkey { get; set; }
        public string? AESIv { get; set; }
        public int MaximumFileSize { get; set; }
        public string? EwService { get; set; }
        public string? CamsServiceUrl { get; set; }
        public string? ApiKey { get; set; }
        public string? BaseUrl { get; set; }
        public string? SourceEmailAddress { get; set; }
        public string? CcEmailAddress { get; set; }
        public int ActivationMailExpirationTimeInMinutes { get; set; }
        public int PasswordResetLinkExpirationTimeInMinutes { get; set; }
        public string? EmailOutputPath { get; set; }
        public string? AzureBlob { get; set; }
        public string? AppID { get; set; }
        public string TokenLogin { get; set; }
        public string VerifyTokenURL { get; set; }

        public string OneTokenXApiKey { get; set; }
        public string MailAddress { get; set; }
        public string LdapService { get; set; }
        public int MaxAccount { get; set; }
        public VirtualAccount VirtualAccount { get; set; }
        public EmailTemplatesCode EmailTemplatesCode { get; set; }
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int AccessTokenExpiryInSeconds { get; set; }
        public int RefreshTokenExpiryInDays { get; set; }
    }

    public class AccountSettings
    {
        public string BaseUrl { get; set; }
        public string AccountDetails { get; set; }
        public string FullAccountInfo { get; set; }
    }

    public class BlobSettings
    {
        public string AccountKey { get; set; }
        public string AccountName { get; set; }
        public string AzureBlobStorageBlobUri { get; set; }
        public string ContainerName { get; set; }
        public string ConnectionString { get; set; }
    }

    public class OtpSettings
    {
        public string OTPCentralService { get; set; }
        public string OTPHashKey { get; set; }
        public string OTPClientId { get; set; }
        public bool OTPIsHttpsOtp { get; set; }
        public bool EnableOtp { get; set; }
    }

    public class VirtualAccount
    {
        public string BaseUrl { get; set; }
        public string CreateAccount { get; set; }
        public string GetAccountCreatedByPrefix { get; set; }
        public string GetTransactionByAccountNumber { get; set; }
        public string GetTransactionsByDate { get; set; }
        public string GetTransactionById { get; set; }
        public string GetInflowByAccountNumber { get; set; }
        public string CreateMultipleAccount { get; set; }
        public string GetUsersCount { get; set; }
        public string GetActiveUsersCount { get; set; }
        public string GetAllInflows { get; set; }
        public string GetInflowsByMonth { get; set; }
        public string GetAllAccountsCount { get; set; }
        public string GetCumulativeInflowByAccountNumber { get; set; }
    }

    public class EmailTemplatesCode
    {
        public string SigninRequest { get; set; }
        public string BranchAdded { get; set; }
        public string ECollectWebsite { get; set; }
        public string ECollectAdminWebsite { get; set; }
        public string DelinedProfile { get; set; }
        public string ApprovedProfile { get; set; }
        public string ResetPassword { get; set; }
        public string PaymentInvoice { get; set; }
        public string? AdminAddition { get; set; }
        public string? PaymentInvoiceBulk { get; set; }
        public string? SignUpTemplate { get; set; }
        public string? SessionDeactivation { get; set; }
    }
}