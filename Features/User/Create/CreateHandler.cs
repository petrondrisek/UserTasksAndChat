namespace UserTasksAndChat.Features.User.Create
{
    public class CreateHandler: IRequestHandler<CreateCommand, CreateResult>
    {
        private readonly ApplicationDbContext _context;

        public CreateHandler(ApplicationDbContext context) => _context = context;

        public async Task<CreateResult> Handle(CreateCommand request, CancellationToken ct)
        {
            // Check if username or email already exists.
            var exists = await _context.Users
                                .AnyAsync(u => u.Email == request.Email || u.Username == request.Username, ct);

            if (exists)
                throw new ValidationException("User with this username or email already exists.");


            // Create
            var user = new Domain.Entities.User(request.Username, request.Email);

            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);

            return new CreateResult(user.Id, user.Username, user.Email);
        }
    }
}
