using UserTasksAndChat.Features.Mission.UploadFile;

namespace UserTasksAndChat.Features.Mission.Create
{
    public class CreateHandler : IRequestHandler<CreateCommand, CreateResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IMediator _mediator;

        public CreateHandler(
            ApplicationDbContext context,
            ICurrentUserService currentUser,
            IMediator mediator
        ) {
            _context = context;
            _currentUser = currentUser;
            _mediator = mediator;
        }

        public async Task<CreateResult> Handle(CreateCommand request, CancellationToken cancellationToken) {
            var missionId = Guid.NewGuid();
            var currentUserId = _currentUser.UserId ?? throw new UnauthorizedException("You are not logged in.");

            var mission = new Domain.Entities.Mission(request.Title, request.Description);
            mission.SyncUsers(
                request.Users.Append(new MissionUserDto(currentUserId, MissionUserType.Author)).ToList(), 
                currentUserId
            );
            mission.SyncTags(request.Tags);
            mission.AddFiles(request.Files);

            await _context.Missions.AddAsync(mission, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            // Call notification event to upload files
            await _mediator.Publish(new UploadFilesNotification(missionId, request.Files), cancellationToken);

            return new CreateResult(mission.Title);
        }
    }
}
