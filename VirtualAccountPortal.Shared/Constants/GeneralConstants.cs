namespace VirtualAccountPortal.Shared.Constants
{
    public static class ActiveStatuses
    {
        public static readonly string ACTIVE = "ACTIVE";
        public static readonly string INACTIVE = "INACTIVE";
        public static readonly string ALL = "ALL";
    }

    public static class GeneralConstants
    {
        public const string DEFAULT_COUNTRY_CODE = "+234";
    }

    public static class DateFormatConstants
    {
        public const string FULL = "yyyy-MM-dd hh:mm:ss tt";
        public const string Compact = "yyyyMMddHHmmss";
    }

    public class AccountActivationStatuses
    {
        public static readonly string ACCOUNT_ACTIVATED = "ACCOUNT_ACTIVATED";
        public static readonly string EMAIL_CONFIRMED_ALREADY = "EMAIL_CONFIRMED_ALREADY";
        public static readonly string EMAIL_VERIFICATION_LINK_HAS_EXPIRED = "EMAIL_VERIFICATION_LINK_HAS_EXPIRED";
    }

    public class PasswordResetStatuses
    {
        public static readonly string PASSWORD_HAS_BEEN_RESET = "PASSWORD_HAS_BEEN_RESET";
        public static readonly string PASSWORD_HAS_BEEN_RESET_ALREADY = "PASSWORD_HAS_BEEN_RESET_ALREADY";
        public static readonly string PASSWORD_RESET_LINK_HAS_EXPIRED = "PASSWORD_RESET_LINK_HAS_EXPIRED";
        public static readonly string PASSWORD_RESET_VERIFIED = "PASSWORD_RESET_VERIFIED";
    }
}