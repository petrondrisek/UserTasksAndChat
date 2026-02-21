using MediatR;
using Microsoft.EntityFrameworkCore;
using UserTasksAndChat.Common.Exceptions;
using UserTasksAndChat.Domain.Services.User;
using UserTasksAndChat.Infrastructure.Persistance;

namespace UserTasksAndChat.Features.Mission.GetUserMission
{
    public class GetUserMissionHandler : IRequestHandler<GetUserMissionQuery, GetUserMissionResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly ICurrentUserService _currentUser;
        public GetUserMissionHandler(
            ApplicationDbContext context,
            ICurrentUserService currentUser)
        {
            _context = context;
            _currentUser = currentUser;
        }

        public async Task<GetUserMissionResult> Handle(GetUserMissionQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");
            var query = _context.Missions
                .Include(m => m.Tags)
                .Include(m => m.Users.Where(u => u.UserId == userId)) // Currently logged user last visit (MissionUser)
                .Include(m => m.Messages.OrderByDescending(c => c.Id).Take(1)) // Last chat message (MissionChat)
                .AsNoTracking();

            query = query.Where(m => m.Users.Any(u => u.UserId == userId));

            if(!String.IsNullOrEmpty(request.Tag))
                query = query.Where(m => 
                            m.Tags.Any(t => t.Name == request.Tag) &&
                            m.IsCompleted == request.Completed);

            var count = await query.CountAsync(cancellationToken);
            var missions = await query
                                .Skip(request.Offset)
                                .Take(request.Limit)
                                .ToArrayAsync();

            return new GetUserMissionResult(count, missions);
        }
    }
}
