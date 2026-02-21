namespace UserTasksAndChat.Features.Auth.Logout
{
    public record LogoutCommand(
        string RefreshToken
    ) : IRequest<Unit>;
}
