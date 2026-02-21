namespace UserTasksAndChat.Features.User.Create
{
    public record CreateResult(
        Guid UserId,
        string Username,
        string Email
    );
}
