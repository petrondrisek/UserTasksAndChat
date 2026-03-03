namespace UserTasksAndChat.Features.User.Update
{
    public class UpdateHandler: IRequestHandler<UpdateCommand, UserResponse>
    {
        private readonly ApplicationDbContext _context;

        public UpdateHandler(ApplicationDbContext context) => _context = context;

        public async Task<UserResponse> Handle(UpdateCommand request, CancellationToken ct)
        {
            var userId = request.UserId ?? throw new NotFoundException("User", Guid.Empty);
            
            var user = await _context.Users.FindAsync(userId, ct);
            if (user == null)
                throw new NotFoundException("User", userId);

            // Check if email already exists
            var exists = await _context.Users
                                .FirstOrDefaultAsync(u => u.Email == request.Email, ct);

            if (exists != null && exists.Id != userId)
                throw new ValidationException("User with this username or email already exists.");

            // Update
            user.Update(request.FirstName, request.LastName, request.Email, true, request.Permissions.ToList());

            if (request.ResetPassword)
                user.ResetPassword();

            _context.Users.Update(user);
            await _context.SaveChangesAsync(ct);

            return user.ToResponse();
        }
    }
}
