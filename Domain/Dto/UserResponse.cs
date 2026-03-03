namespace UserTasksAndChat.Domain.Dto
{
    public record UserResponse(
        Guid Id,
        string Username,
        string Email,
        string FirstName,
        string LastName,
        IReadOnlyList<UserPermission> Permissions
    );
}
