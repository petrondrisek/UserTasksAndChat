namespace UserTasksAndChat.Common.Configuration
{
    public static class Cors
    {
        public static IServiceCollection AddCorsServices(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularApp",
                    builder => builder.WithOrigins(Environment.GetEnvironmentVariable("ALLOWED_ORIGINS") 
                                                        ?? "http://localhost:4200")
                                      .AllowAnyMethod()
                                      .AllowAnyHeader()
                                      .AllowCredentials()
                );
            });
            return services;
        }
    }
}
