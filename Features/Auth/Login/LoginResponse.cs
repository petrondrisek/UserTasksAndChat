namespace UserTasksAndChat.Features.Auth.Login
{
    public record LoginResponse(
        string AccessToken,
        string RefreshToken,
        UserResponse User,
        bool ResetPassword
    );
}
