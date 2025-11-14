namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeApproverRequirement : IAuthorizationRequirement
    {
        public ShouldBeApproverRequirement()
        {
        }
    }

    public class ShouldBeApproverRequirementHandler : AuthorizationHandler<ShouldBeApproverRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeApproverRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type == "isApprover"))
                return Task.CompletedTask;

            var claim = context.User
               .Claims.FirstOrDefault(x => x.Type == "isApprover");
            var role = claim.Value;

            // check if the claim equals to either Admin or Editor
            // if satisfied, set the requirement as success
            if (role == "true")
            {
                context.Succeed(requirement);
            }
            //context.Fail();
            return Task.CompletedTask;
        }
    }
}