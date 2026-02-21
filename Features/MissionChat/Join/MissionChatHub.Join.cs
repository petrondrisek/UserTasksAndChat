using UserTasksAndChat.Features.MissionChat.Join;

namespace UserTasksAndChat.Infrastructure.Hubs
{
    public partial class MissionChatHub
    {
        public async Task JoinMissionGroup(Guid missionId)
        { 
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");
            var result = await _mediator.Send(new JoinCommand(missionId));

            await Groups.AddToGroupAsync(Context.ConnectionId, GetMissionGroupName(missionId));

            _logger.LogInformation("User {UserId} joined mission group {MissionId} with connection {ConnectionId}",
                userId, missionId, Context.ConnectionId);
        }
    }
}
