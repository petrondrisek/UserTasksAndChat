namespace UserTasksAndChat.Features.Auth.RefreshToken
{
    public record RefreshTokenResponse(
        string AccessToken,
        string NewRefreshToken
    );
}
