using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using VirtualAccountPortal.Shared.Constants;
using VirtualAccountPortal.Shared.Utils;

namespace VirtualAccountPortal.API.MiddleWare
{
    public class ValidationExceptionFilter : ActionFilterAttribute
    {
        private readonly ILogger<ValidationExceptionFilter> _logger;

        public ValidationExceptionFilter(ILogger<ValidationExceptionFilter> logger)
        {
            _logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                context.HttpContext.Response.ContentType = "application/json";
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                var errors = context.ModelState.Values.Where(v => v.Errors.Count > 0)
                    .SelectMany(v => v.Errors)
                    .Select(v => v.ErrorMessage)
                    .ToList();

                _logger.LogError($"Validation error occurred: {Util.Serializer(errors)}");

                var responseObj = new ServiceResponse<object>
                {
                    ErrorCode = CustomResponseCode.BadRequest,
                    Message = CustomResponseMsg.ValidationError,
                    Data = errors
                };

                context.Result = new JsonResult(responseObj);
            }
        }
    }
}