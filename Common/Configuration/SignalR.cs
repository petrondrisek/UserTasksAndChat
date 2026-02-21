using Microsoft.AspNetCore.SignalR;
using UserTasksAndChat.Infrastructure.Configuration;
using UserTasksAndChat.Infrastructure.Hubs;

namespace UserTasksAndChat.Common.Configuration
{
    public static class SignalR
    {
        public static IServiceCollection AddSignalRServices(this IServiceCollection services)
        {
            services.AddSignalR(options =>
            {
                options.AddFilter<HubExceptionHandler>();
            });

            return services;
        }

        public static WebApplication AddHubsConfiguration(this WebApplication app)
        {
            app.MapHub<MissionChatHub>("/hubs/mission-chat");

            return app;
        }
    }
}
