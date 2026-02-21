using MediatR;
using Microsoft.EntityFrameworkCore;
using UserTasksAndChat.Domain.Services;
using UserTasksAndChat.Infrastructure.Persistance;

namespace UserTasksAndChat.Features.Mission.UploadFile
{
    public class UploadFilesHandler : INotificationHandler<UploadFilesNotification>
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileService;
        private readonly ILogger<UploadFilesHandler> _logger;

        public UploadFilesHandler(
            ApplicationDbContext context,
            IFileStorageService fileService,
            ILogger<UploadFilesHandler> logger
        )
        {
            _context = context;
            _fileService = fileService;
            _logger = logger;
        }

        public async Task Handle(UploadFilesNotification notification, CancellationToken cancellationToken)
        {
            foreach (var file in notification.missionFiles)
            {
                var missionFile = await _context.MissionFiles.FirstOrDefaultAsync(m =>
                        m.MissionId == notification.missionId &&
                        m.TempPath == file.TempPath,
                        cancellationToken);

                if (missionFile == null)
                {
                    _logger.LogError("[MissionUploadFileHandler] Missing MissionFile database record for Mission: {MissionId}, Temp: {TempPath}",
                                     notification.missionId, file.TempPath);
                    continue;
                }

                var finalPath = $"Missions/{notification.missionId}/{Guid.NewGuid()}-{file.Filename}";

                try
                {
                    await _fileService.MoveFileAsync(file.TempPath, finalPath);

                    missionFile.SetUploaded(finalPath);
                }
                catch (Exception ex)
                {
                    missionFile.SetFailed();

                    _logger.LogError(ex, "[MissionUploadFileHandler] Move failed. Mission: {MissionId}, TempPath: {TempPath}, File: {Filename}, finalPath: {FinalPath}",
                                          notification.missionId, file.TempPath, file.Filename, finalPath);
                }
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
