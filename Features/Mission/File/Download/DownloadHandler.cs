namespace UserTasksAndChat.Features.Mission.Files.Download
{
    public class DownloadHandler : IRequestHandler<DownloadQuery, DownloadResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IFileStorageService _fileStorageService;

        public DownloadHandler(
            ApplicationDbContext context, 
            ICurrentUserService currentUser,
            IFileStorageService fileStorageService
        ) {
            _context = context;
            _currentUser = currentUser;
            _fileStorageService = fileStorageService;
        }

        public async Task<DownloadResult> Handle(DownloadQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in");
            var missionFile = await _context.MissionFiles
                                        .Where(m =>
                                            m.Id == request.MissionFileId &&
                                            m.Mission != null &&
                                            m.Mission.Users.Any(u => u.UserId == userId))
                                        .FirstOrDefaultAsync(cancellationToken);

            if (missionFile == null || missionFile.PublicPath == null)
                throw new ForbiddenException("You're not allowed to download this file.");

            var fullPath = _fileStorageService.GetFullPath(missionFile.PublicPath);
            var contentType = _fileStorageService.GetFileContentType(missionFile.PublicPath);

            return new DownloadResult(fullPath, missionFile.Name, contentType);
        }
    }
}
