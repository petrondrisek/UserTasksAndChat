using MediatR;
using UserTasksAndChat.Common.Exceptions;
using UserTasksAndChat.Domain.Services;
using UserTasksAndChat.Infrastructure.Persistance;

namespace UserTasksAndChat.Features.Mission.RemoveFile
{
    public class RemoveFileHandler :
        IRequestHandler<RemoveFileCommand, Unit>,
        INotificationHandler<RemoveFileNotification>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMediator _mediator;
        private readonly ILogger<RemoveFileHandler> _logger;
        private readonly IFileStorageService _fileStorage;

        public RemoveFileHandler(
            ApplicationDbContext context,
            IMediator mediator,
            ILogger<RemoveFileHandler> logger,
            IFileStorageService fileStorage
        )
        {
            _context = context;
            _mediator = mediator;
            _logger = logger;
            _fileStorage = fileStorage;
        }

        public async Task<Unit> Handle(RemoveFileCommand request, CancellationToken cancellationToken)
        {
            var missionFile = await _context.MissionFiles.FindAsync(request.MissionFileId, cancellationToken)
                ?? throw new NotFoundException("MissionFile", request.MissionFileId);


            missionFile.SetDeleted();
            _context.MissionFiles.Update(missionFile);
            await _context.SaveChangesAsync(cancellationToken);

            await _mediator.Publish(new RemoveFileNotification(missionFile.Id));

            return await Unit.Task;
        }

        public async Task Handle(RemoveFileNotification request, CancellationToken cancellationToken)
        {
            var missionFile = await _context.MissionFiles.FindAsync(request.MissionFileId, cancellationToken);
            if (missionFile == null)
            {
                _logger.LogError("[RemoveFileHandler] MissionFile record not found, ID: {MissionFileId}", request.MissionFileId);
                return;
            }

            if (!String.IsNullOrEmpty(missionFile.PublicPath))
            {
                _fileStorage.DeleteFile(missionFile.PublicPath);
                _context.MissionFiles.Remove(missionFile);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
