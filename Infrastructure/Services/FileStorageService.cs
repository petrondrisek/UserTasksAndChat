using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using UserTasksAndChat.Common.Configuration.Config;

namespace UserTasksAndChat.Infrastructure.Services
{
    public class FileStorageService: IFileStorageService
    {
        private readonly string _storageRoot;

        public FileStorageService(IOptions<FileStorageOptions> options)
        {
            var basePath = options.Value.BasePath;

            _storageRoot = Path.IsPathRooted(basePath)
            ? basePath
            : Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, basePath));
        }

        public void DeleteFile(string relativePath)
        {
            var path = GetValidatedPath(relativePath);
            if (File.Exists(path)) File.Delete(path);
        }

        public string GetFullPath(string relativePath)
        {
            var path = GetValidatedPath(relativePath);
            return path;
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string folder)
        {
            var uniqueName = $"{Guid.NewGuid()}_{fileName}";
            var relativePath = Path.Combine(folder, uniqueName).Replace("\\", "/");
            var fullPath = GetValidatedPath(relativePath);

            var directory = Path.GetDirectoryName(fullPath);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory!);

            using var targetStream = new FileStream(fullPath, FileMode.Create);
            await fileStream.CopyToAsync(targetStream);

            return relativePath;
        }

        public async Task MoveFileAsync(string relativeSourcePath, string relativeDestinationPath)
        {
            var source = GetValidatedPath(relativeSourcePath);
            var dest = GetValidatedPath(relativeDestinationPath);

            if (!File.Exists(source))
                throw new NotFoundException($"File {relativeSourcePath}", Guid.Empty);

            var destDir = Path.GetDirectoryName(dest);
            if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir!);

            // Task.Run for not blocking I/O
            await Task.Run(() => File.Move(source, dest, overwrite: true));
        }

        public string GetFileContentType(string relativePath)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(GetValidatedPath(relativePath), out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return contentType;
        }

        // Helper method
        private string GetValidatedPath(string relativePath)
        {
            var combinedPath = Path.GetFullPath(Path.Combine(_storageRoot, relativePath));
            if (!combinedPath.StartsWith(_storageRoot, StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedException("Access forbidden."); // throws when user leaves allowed directory
            }
            return combinedPath;
        }
    }
}
