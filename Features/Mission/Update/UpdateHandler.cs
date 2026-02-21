using MediatR;
using UserTasksAndChat.Common.Exceptions;
using UserTasksAndChat.Domain.Services.User;
using UserTasksAndChat.Features.Mission.UploadFile;
using UserTasksAndChat.Infrastructure.Persistance;

namespace UserTasksAndChat.Features.Mission.Update
{
    public class UpdateHandler : IRequestHandler<UpdateCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly IMediator _mediator;

        public UpdateHandler(
            ApplicationDbContext context,
            ICurrentUserService currentUser,
            IMediator mediator
        )
        {
            _context = context;
            _currentUser = currentUser;
            _mediator = mediator;
        }

        public async Task<Unit> Handle(UpdateCommand request, CancellationToken cancellationToken)
        {
            var missionId = request.MissionId ?? throw new NotFoundException("Mission", Guid.Empty);
            var currentUserId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");

            var mission = await _context.Missions.FindAsync(missionId, cancellationToken);
            if (mission == null)
                throw new NotFoundException("Mission", missionId);

            mission.SyncUsers(request.Users, currentUserId);
            mission.SyncTags(request.Tags);
            mission.Update(request.Title, request.Description, request.Deadline);
          
            await _context.SaveChangesAsync(cancellationToken);

            // Call notification event to upload files
            await _mediator.Publish(new UploadFilesNotification(missionId, request.Files), cancellationToken);

            return Unit.Value;
        }
    }
}
