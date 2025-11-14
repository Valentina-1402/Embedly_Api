using System.Net;

namespace VirtualAccountPortal.Shared.Exceptions
{
    public class BaseException : Exception
    {
        public HttpStatusCode StatusCode { get; set; }
        public bool IsValidationIssues { get; set; }

        public BaseException(HttpStatusCode statusCode)
        {
            StatusCode = statusCode;
        }

        public BaseException(HttpStatusCode statusCode, string message, bool isValidationIssues = false) : base(message)
        {
            StatusCode = statusCode;
            IsValidationIssues = isValidationIssues;
        }
    }
}