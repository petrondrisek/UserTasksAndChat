using Microsoft.AspNetCore.SignalR;
using UserTasksAndChat.Features.MissionChat.Delete;

namespace UserTasksAndChat.Infrastructure.Hubs
{
    public partial class MissionChatHub
    {
        public async Task DeleteMessage(Guid missionId, Guid messageId)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User is not logged in.");

            var result = await _mediator.Send(new DeleteCommand(messageId, missionId));

            await Clients.Group(GetMissionGroupName(missionId))
                    .SendAsync("DeleteMessage", messageId);

            _logger.LogInformation("Message {MessageId} deleted from mission {MissionId} by user {UserId}",
                messageId, missionId, userId);
        }
    }
}
