namespace UserTasksAndChat.Features.User.Get
{
    public class GetHandler: IRequestHandler<GetQuery, UserResponse>
    {
        private readonly ApplicationDbContext _context;

        public GetHandler(ApplicationDbContext context) => _context = context;

        public async Task<UserResponse> Handle(GetQuery request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(request.UserId, ct);
            if (user == null)
                throw new NotFoundException("User", request.UserId);

            return user.ToResponse();
        }
    }
}
