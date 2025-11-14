namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeAdminOrInitiatorOrApproverRequirement : IAuthorizationRequirement
    {
        public ShouldBeAdminOrInitiatorOrApproverRequirement()
        {
        }
    }

    public class ShouldBeAdminOrInitiatorOrApproverRequirementHandler : AuthorizationHandler<ShouldBeAdminOrInitiatorOrApproverRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeAdminOrInitiatorOrApproverRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type != "isApprover" || x.Type != "isInitiator" || x.Type != "isAdmin"))
                return Task.CompletedTask;

            var claimApprover = context.User.Claims.FirstOrDefault(x => x.Type == "isApprover");
            var claimInitiator = context.User.Claims.FirstOrDefault(x => x.Type == "isInitiator");
            var claimAdmin = context.User.Claims.FirstOrDefault(x => x.Type == "isAdmin");

            if (claimApprover.Value == "true" || claimAdmin.Value == "true" || claimInitiator.Value == "true")
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            //context.Fail();
            return Task.CompletedTask;
        }
    }
}