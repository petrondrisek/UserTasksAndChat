using Microsoft.AspNetCore.Authorization;

namespace UserTasksAndChat.Infrastructure.Security
{
    public class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var claimValue = context.User.FindFirst("permissions")?.Value;

            if (int.TryParse(claimValue, out var permsInt))
            {
                var userPerms = (UserPermission)permsInt;
                if (userPerms.HasFlag(requirement.Permission))
                {
                    context.Succeed(requirement);
                }
            }
            
            return Task.CompletedTask;
        }
    }

    public record PermissionRequirement(UserPermission Permission) : IAuthorizationRequirement;
}
