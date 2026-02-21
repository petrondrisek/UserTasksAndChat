namespace UserTasksAndChat.Features.Mission.Files.Download
{
    public record DownloadQuery(Guid MissionFileId) : IRequest<DownloadResult>;
}
