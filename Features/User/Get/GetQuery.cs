namespace UserTasksAndChat.Features.User.Get
{
    public record GetQuery(
        Guid UserId
    ): IRequest<UserResponse>;
}
