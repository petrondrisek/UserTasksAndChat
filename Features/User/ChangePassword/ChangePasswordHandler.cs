using Microsoft.AspNetCore.Identity;

namespace UserTasksAndChat.Features.User.ChangePassword
{
    public class ChangePasswordHandler: IRequestHandler<ChangePasswordCommand, Unit>
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<Domain.Entities.User> _passHasher;

        public ChangePasswordHandler(
            ApplicationDbContext context,
            IPasswordHasher<Domain.Entities.User> passHasher
        ){
            _context = context;
            _passHasher = passHasher;
        }

        public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken ct)
        {
            var userId = request.UserId ?? throw new UnauthorizedException("User ID not provided to change password.");

            var user = await _context.Users.FindAsync(userId, ct);
            if(user == null)
                throw new NotFoundException("User", request.UserId.Value);

            if(user.Password != null)
            { 
                if(_passHasher.VerifyHashedPassword(user, user.Password, request.Password) == PasswordVerificationResult.Failed)
                    throw new UnauthorizedException($"Invalid password.");
            }

            var newHashedPassword = _passHasher.HashPassword(user, request.NewPassword);
            user.UpdatePassword(newHashedPassword);
            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return await Unit.Task;
        }


    }
}
