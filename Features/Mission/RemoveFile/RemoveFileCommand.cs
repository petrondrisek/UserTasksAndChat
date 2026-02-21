using MediatR;

namespace UserTasksAndChat.Features.Mission.RemoveFile
{
    public record RemoveFileCommand(
        Guid MissionFileId
    ): IRequest<Unit>
    {}
}
