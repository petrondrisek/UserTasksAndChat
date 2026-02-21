namespace UserTasksAndChat.Features.Auth.RefreshToken
{
    public class RefreshTokenHandler : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
    {
        private readonly ApplicationDbContext _context;
        private readonly ITokenGenerator _tokenGen;

        public RefreshTokenHandler(
            ApplicationDbContext context,
            ITokenGenerator tokenGen
        ) {
            _context = context;
            _tokenGen = tokenGen;
        }

        public async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
        {
            var storedToken = await _context.UserRefreshTokens
                                                .Include(u => u.User)
                                                .Where(u => u.Token == request.RefreshToken)
                                                .FirstOrDefaultAsync(ct);

            if (storedToken == null || storedToken.ExpiresAt < DateTime.UtcNow)
                throw new UnauthorizedException("Invalid refresh token.");

            var user = storedToken.User;
            if (user == null || !user.IsActive)
                throw new UnauthorizedException("Invalid refresh token.");

            // Remove received refresh token
            _context.UserRefreshTokens.Remove(storedToken);

            // Remove all expired tokens
            await _context.UserRefreshTokens
                    .Where(u => u.UserId == user.Id && u.ExpiresAt <= DateTime.UtcNow)
                    .ExecuteDeleteAsync(ct);

            // New token
            var newAccessToken = _tokenGen.GenerateJwtToken(user);
            var newRefreshTokenString = _tokenGen.GenerateRefreshToken();

            var newRefreshTokenEntity = new UserRefreshToken(newRefreshTokenString, user.Id, DateTime.UtcNow.AddDays(7));
            await _context.UserRefreshTokens.AddAsync(newRefreshTokenEntity, ct);

            await _context.SaveChangesAsync(ct);

            return new RefreshTokenResponse(newAccessToken, newRefreshTokenString);
        }
    }
}
