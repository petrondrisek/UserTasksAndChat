namespace UserTasksAndChat.Features.Mission.GetUserMission
{
    public record GetUserMissionResult(
        int Count, 
        IReadOnlyList<UserTasksAndChat.Domain.Entities.Mission> Missions
    );
}
