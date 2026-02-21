using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace UserTasksAndChat.Infrastructure.Security;

public class CurrentUserService : ICurrentUserService
{
    private readonly IUserContext _userContext;

    public CurrentUserService(IUserContext userContext)
    {
        _userContext = userContext;
    }

    public ClaimsPrincipal? User => _userContext.User;

    public bool IsAuthenticated => UserId.HasValue;

    public Guid? UserId =>
        Guid.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public string Username => User?.FindFirstValue(ClaimTypes.Name) ?? "";
    public string Email => User?.FindFirstValue(ClaimTypes.Email) ?? "";
    public IReadOnlyList<UserPermission> Permissions => GetPermission();

    private IReadOnlyList<UserPermission> GetPermission()
    {
        var permission = User?.FindFirstValue("permissions");

        if (string.IsNullOrEmpty(permission) || !int.TryParse(permission, out var permissionInt))
        {
            return Array.Empty<UserPermission>();
        }

        UserPermission userPerms = (UserPermission)permissionInt;

        return Enum.GetValues<UserPermission>()
                       .Where(p => p != UserPermission.User && userPerms.HasFlag(p))
                       .ToList();
    }
}