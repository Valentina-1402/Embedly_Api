namespace VirtualAccountPortal.Core.Services.Interfaces
{
    public interface IMessenger
    {
        Task<bool> SendEmail(string destinationEmail, string sourceEmail, string body, string subject);

        Task SendEmail(string destinationEmail, string sourceEmail, string body, string subject, string ccEmail, byte[] attachment, string attachmentName);

        Task<bool> SendSms(string message, string gsm);
    }
}