namespace UserTasksAndChat.Common
{
    public static class FluentValidation
    {
        public static IServiceCollection AddFluentValidationServices(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(Program).Assembly);

            return services;
        }
    }
}
