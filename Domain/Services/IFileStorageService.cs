namespace UserTasksAndChat.Domain.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string fileName, string folder);

        Task MoveFileAsync(string relativeSourcePath, string relativeDestinationPath);

        void DeleteFile(string relativePath);

        string GetFullPath(string relativePath);

        string GetFileContentType(string relativePath);
    }
}
