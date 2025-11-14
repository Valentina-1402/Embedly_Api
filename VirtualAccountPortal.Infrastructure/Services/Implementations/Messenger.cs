using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using System.ServiceModel;

namespace VirtualAccountPortal.Infrastructure.Services.Implementations
{
    public class Messenger : IMessenger
    {
        private readonly AppSettings _appSettings;
        private readonly ILogger<Messenger> _logger;

        public Messenger(IOptions<AppSettings> appSettings, ILogger<Messenger> logger)
        {
            _appSettings = appSettings.Value;
            _logger = logger;
        }

        public async Task<bool> SendEmail(string destinationEmail, string sourceEmail, string body, string subject)
        {
            var response = false;

            try
            {
                Log.Information("Preparing to send Email notification to {email}", destinationEmail);

                using (EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService)))
                {
                    var notify = await ewsClient.SendMailAsync(destinationEmail, sourceEmail, body, subject);
                    ewsClient.Close();
                    response = notify == "00";

                    Log.Information("Email notification returned a response code-{code}", response);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }

            return response;
        }

        public async Task SendEmail(string destinationEmail, string sourceEmail, string body, string subject, string ccEmail, byte[] attachment, string attachmentName)
        {
            var response = false;

            try
            {
                Log.Information("Preparing to send Email notification to {email}", destinationEmail);

                using (EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService)))
                {
                    await ewsClient.SendMailWithAttachmentAsync(destinationEmail, sourceEmail, body, subject, ccEmail, attachment, attachmentName);
                    ewsClient.Close();
                    //response = notify == "00" ? true : false;

                    Log.Information("Email notification returned a response code-{code}", response);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }

            //return response;
        }

        public async Task<bool> SendSms(string message, string gsm)
        {
            var response = false;

            try
            {
                Log.Information("Preparing to send SMS notification to {phone}", gsm);

                using (EwService.ServiceSoapClient ewsClient = new(new BasicHttpBinding(), new EndpointAddress(_appSettings.EwService)))
                {
                    var notify = await ewsClient.SendSMSAsync(message, gsm);
                    ewsClient.Close();
                    response = notify == "00";

                    Log.Information("Email notification returned a response code-{code}", response);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
            }

            return response;
        }
    }
}