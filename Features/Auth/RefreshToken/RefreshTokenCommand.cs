using MediatR;

namespace UserTasksAndChat.Features.Auth.RefreshToken
{
    public record RefreshTokenCommand(
        string RefreshToken
    ): IRequest<RefreshTokenResponse>;
}
