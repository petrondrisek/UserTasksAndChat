namespace UserTasksAndChat.Features.User.Delete
{
    public class DeleteHandler: IRequestHandler<DeleteCommand, Unit>
    {
        private readonly ApplicationDbContext _context;

        public DeleteHandler(ApplicationDbContext context) => _context = context;

        public async Task<Unit> Handle(DeleteCommand request, CancellationToken ct)
        {
            var user = await _context.Users.FindAsync(request.UserId, ct);

            if(user == null)
                throw new NotFoundException("User", request.UserId);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
