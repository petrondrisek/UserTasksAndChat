namespace UserTasksAndChat.Features.User.Delete
{
    public record DeleteCommand(
        Guid UserId
    ): IRequest<Unit>;
}
