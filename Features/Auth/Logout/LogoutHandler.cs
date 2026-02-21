namespace UserTasksAndChat.Features.Auth.Logout
{
    public class LogoutHandler : IRequestHandler<LogoutCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public LogoutHandler(
            ApplicationDbContext context,
            ICurrentUserService currentUser
        ) {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<Unit> Handle(LogoutCommand request, CancellationToken ct)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("Logout has to include user identificator.");

            var storedToken = await _context.UserRefreshTokens
                                                .Where(u => u.Token == request.RefreshToken)
                                                .FirstOrDefaultAsync(ct);

            if (storedToken != null && storedToken.UserId == userId)
            {
                _context.UserRefreshTokens.Remove(storedToken);
            }

            await _context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
