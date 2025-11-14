namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeInitiatorRequirement : IAuthorizationRequirement
    {
        public ShouldBeInitiatorRequirement()
        {
        }
    }

    public class ShouldBeInitiatorRequirementHandler : AuthorizationHandler<ShouldBeInitiatorRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeInitiatorRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type == "isInitiator"))
                return Task.CompletedTask;

            var claim = context.User
               .Claims.FirstOrDefault(x => x.Type == "isInitiator");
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