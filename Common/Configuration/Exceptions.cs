using UserTasksAndChat.Infrastructure.Configuration;

namespace UserTasksAndChat.Common.Configuration
{
    public static class Exceptions
    {
        public static IServiceCollection AddExceptionsServices(this IServiceCollection services)
        {
            services.AddExceptionHandler<ExceptionHandler>();
            services.AddProblemDetails();

            return services;
        }
    }
}
