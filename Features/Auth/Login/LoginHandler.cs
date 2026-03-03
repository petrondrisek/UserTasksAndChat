using Microsoft.AspNetCore.Identity;
using UserTasksAndChat.Features.Auth.Login.Exceptions;

namespace UserTasksAndChat.Features.Auth.Login
{
    public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Domain.Entities.User> _passHash;
        private readonly ITokenGenerator _tokenGen;
        
        public LoginHandler(
            ApplicationDbContext context,
            IPasswordHasher<Domain.Entities.User> passHash,
            ITokenGenerator tokenGen
        )
        {
            _context = context;
            _passHash = passHash;
            _tokenGen = tokenGen;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username, ct);
            if (user == null)
                throw new IncorrectCredentialsException();

            // Verify password
            if (user.Password != null)
            {
                if (_passHash.VerifyHashedPassword(user, user.Password, request.Password) == PasswordVerificationResult.Failed)
                    throw new IncorrectCredentialsException();
            }

            // Token
            var accessToken = _tokenGen.GenerateJwtToken(user);
            var refreshTokenString = _tokenGen.GenerateRefreshToken();

            // Store
            var refreshTokenEntity = new UserRefreshToken(refreshTokenString, user.Id, DateTime.UtcNow.AddDays(7));
            
            await _context.UserRefreshTokens.AddAsync(refreshTokenEntity, ct);
            await _context.SaveChangesAsync(ct);

            return new LoginResponse(
                accessToken,
                refreshTokenString,
                user.ToResponse(),
                user.Password == null
            );
        }
    }
}
