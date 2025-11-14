namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeRootAdminRequirement : IAuthorizationRequirement
    {
        public ShouldBeRootAdminRequirement()
        {
        }
    }

    public class ShouldBeRootAdminRequirementHandler : AuthorizationHandler<ShouldBeRootAdminRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeRootAdminRequirement requirement)
        {
            if (!context.User.HasClaim(x => x.Type == "isRootAdmin"))
                return Task.CompletedTask;

            var claim = context.User
               .Claims.FirstOrDefault(x => x.Type == "isRootAdmin");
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