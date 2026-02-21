using System.Security.Claims;

namespace UserTasksAndChat.Domain.Services.User
{
    public interface IUserContext
    {
        ClaimsPrincipal? User { get; }
    }
}
