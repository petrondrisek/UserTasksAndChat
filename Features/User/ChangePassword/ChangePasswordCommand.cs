namespace UserTasksAndChat.Features.User.ChangePassword
{
    public record ChangePasswordCommand(
        string Password,
        string NewPassword,
        string NewPasswordRepeat,
        Guid? UserId = null
    ): IRequest<Unit>;
}
