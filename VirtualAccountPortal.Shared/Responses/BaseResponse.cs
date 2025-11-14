using System.Net;

namespace VirtualAccountPortal.Shared.Responses
{
    public abstract class BaseResponse
    {
        public bool success { get; protected set; }

        public BaseResponse(bool value)
        {
            success = value;
        }
    }

    public class BaseApiResponse
    {
        public HttpStatusCode ResponseCode { get; set; }
        public string ResponseDescription { get; set; }
    }
}