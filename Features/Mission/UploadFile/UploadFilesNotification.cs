using MediatR;
using UserTasksAndChat.Domain.Dto;

namespace UserTasksAndChat.Features.Mission.UploadFile
{
    public record UploadFilesNotification(
        Guid missionId,
        IReadOnlyList<MissionFileDto> missionFiles
    ): INotification
    {}
}
