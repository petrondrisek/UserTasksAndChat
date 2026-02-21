namespace UserTasksAndChat.Domain.Dto
{
    public record UserResponse(
        string Username,
        string Email,
        string FirstName,
        string LastName,
        IReadOnlyList<UserPermission> Permissions
    );
}
