namespace UserTasksAndChat.Features.Mission.Get
{
    public class GetHandler : IRequestHandler<GetQuery, GetResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        private readonly ILogger<GetHandler> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public GetHandler(
            ApplicationDbContext context,
            ICurrentUserService currentUser,
            ILogger<GetHandler> logger,
            IServiceScopeFactory scopeFactory
        ) {
            _context = context;
            _currentUser = currentUser;
            _logger = logger;
            _scopeFactory = scopeFactory;
        }
        public async Task<GetResult> Handle(GetQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");
            var mission = await _context.Missions
                            .Include(m => m.Users.Where(u => u.UserId == userId)) // Find relevant user
                            .Include(m => m.Files.Take(3)) // Send 3 files, all from different query
                            .Include(m => m.Tags) // Tags
                            .Include(m => m.Messages.OrderByDescending(c => c.Id).Take(10))
                            .Where(m => 
                                m.Users.Count > 0 && 
                                m.Id == request.MissionId)
                            .FirstAsync(cancellationToken);

            if (mission == null || !mission.Users.Any())
                throw new NotFoundException("Mission", request.MissionId);

            // Update user last visit asynchronously.
            _ = Task.Run(async () =>
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                try
                {
                    await db.MissionUsers
                        .Where(u => u.MissionId == request.MissionId && u.UserId == userId)
                        .ExecuteUpdateAsync(s => s.SetProperty(u => u.LastVisitAt, DateTime.UtcNow));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[GetHandler] Mission last visit was not saved. (MissionId: {MissionId}, UserId: {UserId})",
                        request.MissionId, userId);
                }
            });

            return new GetResult(mission);
        }
    }
}
