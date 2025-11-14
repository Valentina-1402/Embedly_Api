using System.Net;

namespace VirtualAccountPortal.Shared.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException() : base(HttpStatusCode.Unauthorized)
        {
        }

        public UnauthorizedException(string message) : base(HttpStatusCode.Unauthorized, message)
        {
        }
    }
}