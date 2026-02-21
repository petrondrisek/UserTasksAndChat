namespace UserTasksAndChat.Common.Configuration
{
    public static class Database
    {
        public static IServiceCollection AddDatabaseServices(this IServiceCollection services)
        {
            var dbPath = Path.Combine(AppContext.BaseDirectory, "data", "database.dat");
            Console.WriteLine($"File '{dbPath}' will be used as database file.");

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}")
            );
            return services;
        }
    }
}
