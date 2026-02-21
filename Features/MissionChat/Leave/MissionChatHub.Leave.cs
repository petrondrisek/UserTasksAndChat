namespace UserTasksAndChat.Infrastructure.Hubs
{
    public partial class MissionChatHub
    {
        public async Task LeaveMissionGroup(Guid missionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GetMissionGroupName(missionId));

            _logger.LogInformation("Connection {ConnectionId} left mission group {MissionId}",
                Context.ConnectionId, missionId);
        }
    }
}
