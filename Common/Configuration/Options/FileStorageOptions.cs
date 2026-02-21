namespace UserTasksAndChat.Common.Configuration.Config
{
    public class FileStorageOptions
    {
        public const string SectionName = "FileStorage";
        public string BasePath { get; set; } = "data"; // default value is ignored if appsettings.json is set
    }
}
