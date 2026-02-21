using Microsoft.AspNetCore.SignalR;
using UserTasksAndChat.Features.MissionChat.Send;

namespace UserTasksAndChat.Infrastructure.Hubs
{
    public partial class MissionChatHub
    {
        public async Task SendMessageToMission(Guid missionId, string message)
        {
            var userId = _currentUser.UserId ?? throw new UnauthorizedException("User not logged in.");
            var username = _currentUser.Username ?? "";
            var result = await _mediator.Send(new SendCommand(missionId, message));

            await Clients.Group(GetMissionGroupName(missionId))
                    .SendAsync("ReceiveMessage", new MissionChatDto(userId, username, message, result.Date, result.MissionChatId));

            _logger.LogInformation("Message sent to mission {MissionId} by user {UserId}", missionId, userId);
        }
    }
}
