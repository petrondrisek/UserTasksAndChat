namespace UserTasksAndChat.Features.Mission.Files.Info
{
    public record InfoQuery(Guid MissionFileId): IRequest<InfoResult>;
}
