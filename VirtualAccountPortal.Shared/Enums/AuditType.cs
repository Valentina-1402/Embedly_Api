namespace VirtualAccountPortal.Shared.Enums
{
    public enum AuditType
    {
        None = 0,
        Create = 1,
        Update = 2,
        Delete = 3
    }

    public enum NotificationType
    {
        sms = 1,
        email
    }

    public enum OnboardingStatus
    {
        Completed = 1,
        Incomplete,
        Awaiting_Verification,
        Awaiting_Approval,
        Profile_Created,
        Declined
    }

    public enum CustomerRole
    {
        Coorperate_Admin = 1,
        Coorperate_Viewer
    }
}