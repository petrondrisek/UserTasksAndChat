using MediatR;

namespace UserTasksAndChat.Features.Mission.RemoveFile
{
    public record RemoveFileNotification(
        Guid MissionFileId
    ) : INotification;
}
