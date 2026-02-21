using UserTasksAndChat.Common.Configuration.Config;

namespace UserTasksAndChat.Common.Configuration
{
    public static class FileStorage
    {
        public static WebApplicationBuilder AddFileStorageConfiguration(this WebApplicationBuilder builder)
        {
            builder.Services.Configure<FileStorageOptions>(
            builder.Configuration.GetSection(FileStorageOptions.SectionName));

            var storageOptions = builder.Configuration
                .GetSection(FileStorageOptions.SectionName)
                .Get<FileStorageOptions>();

            var dataPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, storageOptions?.BasePath ?? "data"));
            Directory.CreateDirectory(dataPath);
            return builder;
        }
    }
}
