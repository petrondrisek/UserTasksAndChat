using System.Security.Claims;

namespace UserTasksAndChat.Domain.Services.User
{
    public interface ICurrentUserService
    {
        ClaimsPrincipal? User { get; }
        bool IsAuthenticated { get; }
        Guid? UserId { get; }
        string Username { get; }
        string Email { get; }
        IReadOnlyList<UserPermission> Permissions { get; }
    }
}
