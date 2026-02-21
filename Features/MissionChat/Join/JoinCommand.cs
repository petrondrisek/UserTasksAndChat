namespace UserTasksAndChat.Features.MissionChat.Join
{
    public record JoinCommand(Guid MissionId): IRequest<Unit>;
}
