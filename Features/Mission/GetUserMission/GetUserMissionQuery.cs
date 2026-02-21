using MediatR;

namespace UserTasksAndChat.Features.Mission.GetUserMission
{
    public record GetUserMissionQuery(
        int Limit = 10,
        int Offset = 0,
        string? Tag = null,
        bool Completed = false
    ): IRequest<GetUserMissionResult>;
}
