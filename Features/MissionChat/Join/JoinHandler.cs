namespace UserTasksAndChat.Features.MissionChat.Join
{
    public class JoinHandler : IRequestHandler<JoinCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public JoinHandler(ApplicationDbContext context, ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(JoinCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");

            var mission = await _context.Missions
                            .AnyAsync(m =>
                                m.Id == request.MissionId &&
                                m.Users.Any(u => u.UserId == userId),
                                cancellationToken);

            if (!mission)
                throw new ForbiddenException("You don't have access to see this mission.");

            return Unit.Value;
            
        }
    }
}
