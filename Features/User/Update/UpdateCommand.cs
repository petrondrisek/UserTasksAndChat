namespace UserTasksAndChat.Features.User.Update
{
    public record UpdateCommand(
        string FirstName,
        string LastName,
        string Email,
        bool ResetPassword,
        IReadOnlyList<UserPermission> Permissions,
        Guid? UserId = null
    ) : IRequest<UserResponse>;
}
