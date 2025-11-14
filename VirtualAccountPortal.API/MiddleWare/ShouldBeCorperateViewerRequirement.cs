namespace VirtualAccountPortal.API.MiddleWare
{
    public class ShouldBeCorperateViewerRequirement : IAuthorizationRequirement
    {
        public ShouldBeCorperateViewerRequirement()
        {
        }

        public class ShouldBeCorperateViewerRequirementHandler : AuthorizationHandler<ShouldBeCorperateViewerRequirement>
        {
            protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ShouldBeCorperateViewerRequirement requirement)
            {
                if (!context.User.HasClaim(x => x.Type == "isCooperateViewer"))
                    return Task.CompletedTask;

                var claim = context.User
                   .Claims.FirstOrDefault(x => x.Type == "isCooperateViewer");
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
}