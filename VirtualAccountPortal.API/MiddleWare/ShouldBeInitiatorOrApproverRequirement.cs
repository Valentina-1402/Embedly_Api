namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeInitiatorOrApproverRequirement : IAuthorizationRequirement
    {
        public ShouldBeInitiatorOrApproverRequirement()
        {
        }
    }

    public class ShouldBeInitiatorOrApproverRequirementHandler : AuthorizationHandler<ShouldBeInitiatorOrApproverRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeInitiatorOrApproverRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type != "isInitiator" || x.Type != "isApprover"))
                return Task.CompletedTask;

            var claimApprover = context.User.Claims.FirstOrDefault(x => x.Type == "isApprover");
            var claimInitiator = context.User.Claims.FirstOrDefault(x => x.Type == "isInitiator");

            if (claimApprover.Value == "true" || claimInitiator.Value == "true")
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }
            //context.Fail();
            return Task.CompletedTask;
        }
    }
}