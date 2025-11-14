namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeAdminRequirement : IAuthorizationRequirement
    {
        public ShouldBeAdminRequirement()
        {
        }
    }

    public class ShouldBeAdminRequirementHandler : AuthorizationHandler<ShouldBeAdminRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeAdminRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type == "isAdmin"))
                return Task.CompletedTask;

            var claim = context.User
               .Claims.FirstOrDefault(x => x.Type == "isAdmin");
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