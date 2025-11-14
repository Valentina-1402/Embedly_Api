using VirtualAccountPortal.Shared.Exceptions;

namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeCorperateAdminOrViewerRequirement : IAuthorizationRequirement
    {
        public ShouldBeCorperateAdminOrViewerRequirement()
        {
        }
    }

    public class ShouldBeCorperateAdminOrViewerRequirementHandler : AuthorizationHandler<ShouldBeCorperateAdminOrViewerRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeCorperateAdminOrViewerRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type != "isCooperateAdmin" || x.Type != "isCooperateViewer"))
                return Task.FromException(new CustomException("Not allowed"));

            var claimApprover = context.User.Claims.FirstOrDefault(x => x.Type == "isCooperateViewer");
            var claimInitiator = context.User.Claims.FirstOrDefault(x => x.Type == "isCooperateAdmin");

            if (claimApprover.Value == "true" || claimInitiator.Value == "true")
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            return Task.CompletedTask;
        }
    }
}