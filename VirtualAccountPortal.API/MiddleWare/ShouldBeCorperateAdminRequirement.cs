namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeCorperateAdminRequirement : IAuthorizationRequirement
    {
        public ShouldBeCorperateAdminRequirement()
        {
        }
    }

    public class ShouldBeCorperateAdminRequirementHandler : AuthorizationHandler<ShouldBeCorperateAdminRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeCorperateAdminRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type == "isCooperateAdmin"))
                return Task.CompletedTask;

            var claim = context.User
               .Claims.FirstOrDefault(x => x.Type == "isCooperateAdmin");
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