namespace UserTasksAndChat.Features.MissionChat.Send
{
    public class SendHandler : IRequestHandler<SendCommand, SendResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;

        public SendHandler(ApplicationDbContext context, ICurrentUserService currentUser) {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<SendResult> Handle(SendCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");
            // Validate access
            var result = await _context.Missions
                                    .AnyAsync(m => m.Users.Any(u => u.Id == userId));
                    
            if (!result) 
                throw new ForbiddenException("You're not allowed to type in this mission.");

            // Add
            var uuid = Guid.NewGuid();
            var chatMessage = new Domain.Entities.MissionChat(request.MissionId, userId, request.Message, uuid);
            await _context.MissionChats.AddAsync(chatMessage, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return new SendResult(DateTime.UtcNow, uuid);
        }
    }
}
