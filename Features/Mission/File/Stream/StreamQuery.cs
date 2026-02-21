namespace UserTasksAndChat.Features.Mission.Files.Stream
{
    public record StreamQuery(Guid MissionFileId) : IRequest<StreamResult>;
}
