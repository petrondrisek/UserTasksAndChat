namespace UserTasksAndChat.Features.Mission.Get
{
    public record GetQuery(Guid MissionId): IRequest<GetResult>;
}
