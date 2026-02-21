
namespace UserTasksAndChat.Features.MissionChat.Delete
{
    public record DeleteCommand(Guid MissionChatId, Guid MissionId): IRequest<Unit>;
}
