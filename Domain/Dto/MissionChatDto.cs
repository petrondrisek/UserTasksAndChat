namespace UserTasksAndChat.Domain.Dto
{
    public record MissionChatDto(
        Guid UserId,
        string Username,
        string Message,
        DateTime date,
        Guid MissionChatId
    );
}
