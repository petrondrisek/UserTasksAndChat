using UserTasksAndChat.Common.Mission;

namespace UserTasksAndChat.Domain.Dto
{
    public record MissionUserDto(
        Guid UserId,
        MissionUserType Type
    );
}
