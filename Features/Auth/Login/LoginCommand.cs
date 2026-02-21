using MediatR;

namespace UserTasksAndChat.Features.Auth.Login
{
    public record LoginCommand(
        string Username,
        string Password
    ): IRequest<LoginResponse>;
}
