using MediatR;
using UserTasksAndChat.Domain.Dto;

namespace UserTasksAndChat.Features.Mission.Update
{
    public record UpdateCommand(
        string Title,
        string Description,
        DateTime? Deadline = null,
        string[] Tags = null!,
        MissionUserDto[] Users = null!,
        MissionFileDto[] Files = null!,
        Guid? MissionId = null
    ) : IRequest<Unit>;
}
