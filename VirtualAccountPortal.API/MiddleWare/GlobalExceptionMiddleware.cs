using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Net;
using VirtualAccountPortal.Shared.Constants;
using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.API.MiddleWare
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _env;

        public GlobalExceptionMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext httpContext, Exception ex)
        {
            Log.Error($"Error Processing Request\nException: {ex}\nMessage: {ex.InnerException}");

            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)GetStatusCode(ex);

            string errorMessage = ex.InnerException?.Message ?? ex.Message;

            var res = new ServiceResponse<object>();

            if (ex is BaseException)
            {
                BaseException? baseException = ex as BaseException;

                res.ErrorCode = GetResponseCode(baseException?.StatusCode ?? HttpStatusCode.InternalServerError);
                res.Message = baseException?.Message ?? CustomResponseMsg.InternalServer;
                res.Data = null;

                if (baseException?.IsValidationIssues ?? false)
                {
                    string[] validationFailures = errorMessage.Split('|');
                    res.Message = CustomResponseMsg.ValidationError;
                    res.Data = validationFailures;
                }
            }
            else
            {
                res.ErrorCode = GetResponseCode(HttpStatusCode.InternalServerError);
                res.Message = CustomResponseMsg.InternalServer;
                res.Data = _env.IsDevelopment() ? errorMessage : null;
            }

            var options = new JsonSerializerSettings() { ContractResolver = new CamelCasePropertyNamesContractResolver() };

            await httpContext.Response.WriteAsync(JsonConvert.SerializeObject(res, options));
        }

        private static HttpStatusCode GetStatusCode(Exception ex)
        {
            if (ex is not BaseException internalException)
            {
                return HttpStatusCode.InternalServerError;
            }
            return internalException.StatusCode;
        }

        private static string GetResponseCode(HttpStatusCode statusCode)
        {
            string value = string.Empty;

            switch ((int)statusCode)
            {
                case 500:
                    value = CustomResponseCode.InternalServer;
                    break;

                case 417:
                    value = CustomResponseCode.Conflict;
                    break;

                case 400:
                    value = CustomResponseCode.BadRequest;
                    break;

                case 401:
                    value = CustomResponseCode.Unauthorized;
                    break;

                case 404:
                    value = CustomResponseCode.NotFound;
                    break;

                default:
                    break;
            }

            return value;
        }
    }
}