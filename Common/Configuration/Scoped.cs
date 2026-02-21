using Microsoft.AspNetCore.Identity;
using UserTasksAndChat.Infrastructure.Security;
using UserTasksAndChat.Infrastructure.Services;

namespace UserTasksAndChat.Common.Configuration
{
    public static class Scoped
    {
        public static IServiceCollection AddScopedServices(this IServiceCollection services)
        {
            // Identity
            services.AddScoped<IPasswordHasher<Domain.Entities.User>, PasswordHasher<Domain.Entities.User>>();

            // Register user service
            services.AddHttpContextAccessor();
            services.AddScoped<IUserContext, UserContext>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // Services
            services.AddScoped<ITokenGenerator, TokenGenerator>();
            services.AddScoped<IFileStorageService, FileStorageService>();

            return services;
        }
    }
}
