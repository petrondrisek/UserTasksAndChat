namespace UserTasksAndChat.Features.MissionChat.Delete
{
    public class DeleteHandler : IRequestHandler<DeleteCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public DeleteHandler(ApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(DeleteCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");

            var missionChat = await _context.MissionChats
                                    .Where(m =>
                                        m.Id == request.MissionChatId &&
                                        m.UserId == userId &&
                                        m.Mission != null &&
                                        m.Mission.Users.Any(u => u.UserId == userId))
                                    .FirstOrDefaultAsync(cancellationToken);

            if (missionChat == null)
                throw new ForbiddenException("You're not allowed to delete this message.");

            _context.MissionChats.Remove(missionChat);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
