using System.Net;

namespace VirtualAccountPortal.Shared.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException() : base(HttpStatusCode.BadRequest)
        {
        }

        public BadRequestException(string message, bool isValidationIssues = false) : base(HttpStatusCode.BadRequest, message, isValidationIssues)
        {
        }
    }
}