using Microsoft.AspNetCore.Authorization;
using UserTasksAndChat.Infrastructure.Security;

namespace UserTasksAndChat.Common.Configuration
{
    public static class Authorization
    {
        public static IServiceCollection AddAuthorizationServices(this IServiceCollection services)
        {
            services.AddSingleton<IAuthorizationHandler, PermissionHandler>();

            services.AddAuthorization(options =>
            { 
                foreach (var name in Enum.GetNames<UserPermission>())
                {
                    options.AddPolicy(name, policy =>
                        policy.AddRequirements(new PermissionRequirement(Enum.Parse<UserPermission>(name))));
                }
            });
            return services;
        }
    }
}
